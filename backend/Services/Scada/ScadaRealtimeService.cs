using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Scada;
using GeneralAdmin.Backend.Models.Scada;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Scada;

public class ScadaRealtimeService : IScadaRealtimeService
{
    private readonly AppDbContext _context;
    private readonly ISystemContext _systemContext;

    public ScadaRealtimeService(AppDbContext context, ISystemContext systemContext)
    {
        _context = context;
        _systemContext = systemContext;
    }

    /// <summary>设备默认监测项：编码、名称、单位、量程</summary>
    private static readonly (string Code, string Name, string Unit, decimal Min, decimal Max)[] Templates =
    {
        ("TEMP", "温度", "°C", 20m, 80m),
        ("PRESS", "压力", "MPa", 0.2m, 1.2m),
        ("SPEED", "转速", "r/min", 500m, 3000m),
        ("VIB", "振动", "mm/s", 0m, 8m),
    };

    public async Task<ScadaOverviewDto> GetOverviewAsync()
    {
        var systemId = _systemContext.SystemId;
        await EnsurePointsAsync(systemId);

        var points = await _context.ScadaPoints
            .Where(x => x.IsActive)
            .OrderBy(x => x.EquipmentName).ThenBy(x => x.Id)
            .ToListAsync();

        await SimulateAsync(points, systemId);

        // 模拟后重新读取，保证返回最新值
        points = await _context.ScadaPoints
            .Where(x => x.IsActive)
            .OrderBy(x => x.EquipmentName).ThenBy(x => x.Id)
            .ToListAsync();

        var activeAlarms = await _context.ScadaAlarms.CountAsync(x => x.Status == "active");

        var equipments = points
            .GroupBy(x => new { x.EquipmentId, x.EquipmentName })
            .Select(g => new ScadaEquipmentDto
            {
                EquipmentId = g.Key.EquipmentId,
                EquipmentName = g.Key.EquipmentName,
                Status = g.Any(p => p.Status == "alarm") ? "alarm" : "normal",
                Points = g.Select(ToDto).ToList(),
            })
            .OrderBy(x => x.EquipmentName)
            .ToList();

        return new ScadaOverviewDto
        {
            Equipments = equipments,
            TotalPoints = points.Count,
            NormalPoints = points.Count(x => x.Status == "normal"),
            AlarmPoints = points.Count(x => x.Status == "alarm"),
            ActiveAlarms = activeAlarms,
            UpdateTime = DateTime.Now,
        };
    }

    public async Task<List<ScadaPointDto>> GetPointsAsync()
    {
        var systemId = _systemContext.SystemId;
        await EnsurePointsAsync(systemId);

        return await _context.ScadaPoints
            .Where(x => x.IsActive)
            .OrderBy(x => x.EquipmentName).ThenBy(x => x.Id)
            .Select(x => new ScadaPointDto
            {
                Id = x.Id,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.EquipmentName,
                Code = x.Code,
                Name = x.Name,
                Unit = x.Unit,
                MinValue = x.MinValue,
                MaxValue = x.MaxValue,
                CurrentValue = x.CurrentValue,
                Status = x.Status,
                UpdateTime = x.UpdateTime,
            })
            .ToListAsync();
    }

    // ==================== 内部方法 ====================
    /// <summary>为当前系统下的 MES 设备自动创建监测点（每个设备 4 项）</summary>
    private async Task EnsurePointsAsync(int? systemId)
    {
        if (systemId == null) return;

        // SCADA 需要采集 MES 系统中的设备，这里跨系统读取设备清单
        var equipments = await _context.MesEquipments.IgnoreQueryFilters().ToListAsync();
        if (equipments.Count == 0) return;

        var existing = await _context.ScadaPoints
            .Select(x => new { x.EquipmentId, x.Code })
            .ToListAsync();
        var existingKeys = existing.Select(x => $"{x.EquipmentId}:{x.Code}").ToHashSet();

        var added = new List<ScadaPoint>();
        foreach (var equipment in equipments)
        {
            foreach (var tpl in Templates)
            {
                var code = $"{equipment.Code}-{tpl.Code}";
                if (!existingKeys.Add($"{equipment.Id}:{code}")) continue;

                added.Add(new ScadaPoint
                {
                    EquipmentId = equipment.Id,
                    EquipmentName = equipment.Name,
                    Code = code,
                    Name = tpl.Name,
                    Unit = tpl.Unit,
                    MinValue = tpl.Min,
                    MaxValue = tpl.Max,
                    CurrentValue = Math.Round((tpl.Min + tpl.Max) / 2, 2),
                    Status = "normal",
                    UpdateTime = DateTime.Now,
                    IsActive = true,
                });
            }
        }

        if (added.Count > 0)
        {
            _context.ScadaPoints.AddRange(added);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>模拟采集：随机波动、超限尖峰、写历史并联动报警</summary>
    private async Task SimulateAsync(List<ScadaPoint> points, int? systemId)
    {
        if (systemId == null || points.Count == 0) return;

        var now = DateTime.Now;
        var activeAlarms = await _context.ScadaAlarms
            .Where(x => x.Status == "active")
            .ToListAsync();

        var changed = false;
        foreach (var point in points)
        {
            // 10 秒内不重复采集，避免频繁刷新时数据抖动过大
            if ((now - point.UpdateTime).TotalSeconds < 10) continue;

            var span = point.MaxValue - point.MinValue;
            decimal value;

            if (Random.Shared.NextDouble() < 0.05)
            {
                // 5% 概率出现超限尖峰，用于演示报警
                value = Random.Shared.NextDouble() < 0.5
                    ? point.MaxValue + span * (decimal)(0.05 + Random.Shared.NextDouble() * 0.1)
                    : point.MinValue - span * (decimal)(0.05 + Random.Shared.NextDouble() * 0.1);
            }
            else
            {
                var delta = span * (decimal)((Random.Shared.NextDouble() - 0.5) * 0.12);
                value = point.CurrentValue + delta;
                value = Math.Clamp(value, point.MinValue, point.MaxValue);
            }

            value = Math.Round(value, 2);
            var outOfRange = value > point.MaxValue || value < point.MinValue;

            point.CurrentValue = value;
            point.UpdateTime = now;
            point.Status = outOfRange ? "alarm" : "normal";

            _context.ScadaHistorys.Add(new ScadaHistory
            {
                PointId = point.Id,
                PointName = point.Name,
                EquipmentName = point.EquipmentName,
                Value = value,
                RecordTime = now,
            });

            var alarm = activeAlarms.FirstOrDefault(x => x.PointId == point.Id);
            if (outOfRange && alarm == null)
            {
                var diff = value > point.MaxValue ? value - point.MaxValue : point.MinValue - value;
                var level = diff > span * 0.1m ? "critical" : "warning";
                var message = value > point.MaxValue
                    ? $"设备「{point.EquipmentName}」{point.Name}超上限：当前 {value}{point.Unit}，上限 {point.MaxValue}{point.Unit}"
                    : $"设备「{point.EquipmentName}」{point.Name}低于下限：当前 {value}{point.Unit}，下限 {point.MinValue}{point.Unit}";

                var newAlarm = new ScadaAlarm
                {
                    PointId = point.Id,
                    PointName = point.Name,
                    EquipmentId = point.EquipmentId,
                    EquipmentName = point.EquipmentName,
                    Level = level,
                    Message = message,
                    Status = "active",
                    OccurTime = now,
                };
                _context.ScadaAlarms.Add(newAlarm);
                activeAlarms.Add(newAlarm);
            }
            else if (!outOfRange && alarm != null)
            {
                alarm.Status = "cleared";
                alarm.ClearTime = now;
            }

            changed = true;
        }

        if (changed) await _context.SaveChangesAsync();
    }

    private static ScadaPointDto ToDto(ScadaPoint x) => new()
    {
        Id = x.Id,
        EquipmentId = x.EquipmentId,
        EquipmentName = x.EquipmentName,
        Code = x.Code,
        Name = x.Name,
        Unit = x.Unit,
        MinValue = x.MinValue,
        MaxValue = x.MaxValue,
        CurrentValue = x.CurrentValue,
        Status = x.Status,
        UpdateTime = x.UpdateTime,
    };
}
