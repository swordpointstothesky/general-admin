using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Scada;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Scada;

public class ScadaAlarmService : IScadaAlarmService
{
    private readonly AppDbContext _context;

    public ScadaAlarmService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ScadaAlarmDto>> GetAlarmsAsync()
    {
        return await _context.ScadaAlarms
            .OrderByDescending(x => x.Id)
            .Select(x => new ScadaAlarmDto
            {
                Id = x.Id,
                PointId = x.PointId,
                PointName = x.PointName,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.EquipmentName,
                Level = x.Level,
                Message = x.Message,
                Status = x.Status,
                OccurTime = x.OccurTime,
                AckUser = x.AckUser,
                AckTime = x.AckTime,
                ClearTime = x.ClearTime,
                Remark = x.Remark,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<bool> AcknowledgeAlarmAsync(int id, string? user)
    {
        var alarm = await _context.ScadaAlarms.FirstOrDefaultAsync(x => x.Id == id);
        if (alarm == null || alarm.Status != "active") return false;

        alarm.Status = "acknowledged";
        alarm.AckUser = string.IsNullOrWhiteSpace(user) ? "admin" : user.Trim();
        alarm.AckTime = DateTime.Now;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ClearAlarmAsync(int id, string? user)
    {
        var alarm = await _context.ScadaAlarms.FirstOrDefaultAsync(x => x.Id == id);
        if (alarm == null) return false;

        if (alarm.Status != "cleared")
        {
            alarm.Status = "cleared";
            alarm.ClearTime = DateTime.Now;
            alarm.AckUser ??= string.IsNullOrWhiteSpace(user) ? "admin" : user.Trim();
            alarm.AckTime ??= DateTime.Now;
        }
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAlarmAsync(int id)
    {
        var alarm = await _context.ScadaAlarms.FirstOrDefaultAsync(x => x.Id == id);
        if (alarm == null) return false;
        _context.ScadaAlarms.Remove(alarm);
        await _context.SaveChangesAsync();
        return true;
    }
}
