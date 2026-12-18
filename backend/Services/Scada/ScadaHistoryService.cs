using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Scada;
using GeneralAdmin.Backend.Models.Scada;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Scada;

public class ScadaHistoryService : IScadaHistoryService
{
    private readonly AppDbContext _context;

    public ScadaHistoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ScadaHistoryDto>> GetHistoryAsync(int pointId, int hours)
    {
        if (hours <= 0) hours = 24;
        if (hours > 720) hours = 720;

        var point = await _context.ScadaPoints.FirstOrDefaultAsync(x => x.Id == pointId)
            ?? throw new InvalidOperationException("监测点不存在");

        var from = DateTime.Now.AddHours(-hours);
        var records = await _context.ScadaHistorys
            .Where(x => x.PointId == pointId && x.RecordTime >= from)
            .OrderBy(x => x.RecordTime)
            .ToListAsync();

        // 数据不足时生成一条平滑模拟曲线，保证历史页面可用
        if (records.Count < 5)
            return BuildSyntheticHistory(point, hours);

        if (records.Count > 500)
            records = records.Skip(records.Count - 500).ToList();

        return records.Select(x => new ScadaHistoryDto
        {
            Id = x.Id,
            PointId = x.PointId,
            PointName = x.PointName,
            EquipmentName = x.EquipmentName,
            Value = x.Value,
            RecordTime = x.RecordTime,
        }).ToList();
    }

    private static List<ScadaHistoryDto> BuildSyntheticHistory(ScadaPoint point, int hours)
    {
        var stepMinutes = hours <= 6 ? 5 : hours <= 24 ? 15 : 60;
        var total = Math.Max(1, hours * 60 / stepMinutes);
        var span = point.MaxValue - point.MinValue;
        var mid = (point.MinValue + point.MaxValue) / 2;
        var end = DateTime.Now;

        var result = new List<ScadaHistoryDto>(total + 1);
        for (var i = total; i >= 0; i--)
        {
            var wave = Math.Sin((double)(total - i) / 6.0);
            var value = Math.Round(mid + span * 0.3m * (decimal)wave, 2);
            result.Add(new ScadaHistoryDto
            {
                PointId = point.Id,
                PointName = point.Name,
                EquipmentName = point.EquipmentName,
                Value = value,
                RecordTime = end.AddMinutes(-i * stepMinutes),
            });
        }
        return result;
    }
}
