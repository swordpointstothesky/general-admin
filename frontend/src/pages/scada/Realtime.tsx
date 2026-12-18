import { useEffect, useRef, useState } from 'react';
import { toast } from 'sonner';
import api from '@/api';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Loader2, RefreshCw, Activity, AlertTriangle, Gauge, Cpu } from 'lucide-react';

interface Point {
    id: number;
    equipmentId: number;
    equipmentName: string;
    code: string;
    name: string;
    unit: string;
    minValue: number;
    maxValue: number;
    currentValue: number;
    status: string;
    updateTime: string;
}

interface EquipmentRealtime {
    equipmentId: number;
    equipmentName: string;
    status: string;
    points: Point[];
}

interface Overview {
    equipments: EquipmentRealtime[];
    totalPoints: number;
    normalPoints: number;
    alarmPoints: number;
    activeAlarms: number;
    updateTime: string;
}

export default function ScadaRealtime() {
    const [overview, setOverview] = useState<Overview | null>(null);
    const [loading, setLoading] = useState(true);
    const timer = useRef<number | null>(null);

    const load = async (silent = false) => {
        if (!silent) setLoading(true);
        try {
            const res = await api.get('/api/scada/overview');
            setOverview(res.data);
        } catch (err: any) {
            if (!silent) toast.error(err.response?.data?.message || '加载实时数据失败');
        } finally {
            if (!silent) setLoading(false);
        }
    };

    useEffect(() => {
        load();
        timer.current = window.setInterval(() => load(true), 10000);
        return () => {
            if (timer.current) window.clearInterval(timer.current);
        };
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    const percent = (point: Point) => {
        const span = point.maxValue - point.minValue;
        if (span <= 0) return 0;
        return Math.max(0, Math.min(100, ((point.currentValue - point.minValue) / span) * 100));
    };

    const summary = [
        { title: '设备数', value: overview?.equipments.length ?? 0, icon: Cpu },
        { title: '监测点', value: overview?.totalPoints ?? 0, icon: Activity },
        { title: '报警点', value: overview?.alarmPoints ?? 0, icon: AlertTriangle },
        { title: '活动报警', value: overview?.activeAlarms ?? 0, icon: Gauge },
    ];

    if (loading && !overview) {
        return (
            <div className="flex items-center justify-center py-24">
                <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
        );
    }

    return (
        <div className="flex flex-col gap-4 p-1 overflow-y-auto">
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-lg font-semibold">实时监控</h1>
                    <p className="text-sm text-muted-foreground">
                        基于 MES 设备自动生成的监测点，每 10 秒模拟采集一次
                        {overview?.updateTime && ` · 最近更新 ${String(overview.updateTime).replace('T', ' ').slice(0, 19)}`}
                    </p>
                </div>
                <Button variant="outline" size="sm" onClick={() => load()}>
                    <RefreshCw className="mr-1.5 h-4 w-4" />
                    刷新
                </Button>
            </div>

            <div className="grid grid-cols-2 xl:grid-cols-4 gap-4">
                {summary.map((item) => {
                    const Icon = item.icon;
                    return (
                        <Card key={item.title}>
                            <CardHeader className="flex flex-row items-center justify-between pb-2">
                                <CardTitle className="text-sm font-medium text-muted-foreground">{item.title}</CardTitle>
                                <Icon className="h-4 w-4 text-muted-foreground" />
                            </CardHeader>
                            <CardContent>
                                <div className="text-2xl font-semibold">{item.value}</div>
                            </CardContent>
                        </Card>
                    );
                })}
            </div>

            {(overview?.equipments.length ?? 0) === 0 ? (
                <Card>
                    <CardContent className="py-16 text-center text-sm text-muted-foreground">
                        暂无监测设备，请先在 MES「设备监控」中创建设备
                    </CardContent>
                </Card>
            ) : (
                <div className="grid grid-cols-1 xl:grid-cols-2 gap-4">
                    {(overview?.equipments ?? []).map((equipment) => (
                        <Card key={equipment.equipmentId}>
                            <CardHeader className="flex flex-row items-center justify-between pb-3">
                                <CardTitle className="text-base flex items-center gap-2">
                                    <Cpu className="h-4 w-4 text-muted-foreground" />
                                    {equipment.equipmentName}
                                </CardTitle>
                                <Badge
                                    variant={equipment.status === 'alarm' ? 'destructive' : 'default'}
                                    className="font-normal"
                                >
                                    {equipment.status === 'alarm' ? '报警' : '正常'}
                                </Badge>
                            </CardHeader>
                            <CardContent className="space-y-4">
                                {equipment.points.map((point) => (
                                    <div key={point.id} className="space-y-1.5">
                                        <div className="flex items-center justify-between text-sm">
                                            <span className="flex items-center gap-2">
                                                {point.name}
                                                <span className="text-xs text-muted-foreground">
                                                    {point.minValue} ~ {point.maxValue} {point.unit}
                                                </span>
                                            </span>
                                            <span
                                                className={
                                                    point.status === 'alarm'
                                                        ? 'font-semibold text-destructive'
                                                        : 'font-semibold'
                                                }
                                            >
                                                {point.currentValue} {point.unit}
                                            </span>
                                        </div>
                                        <div className="h-2 rounded-full bg-muted overflow-hidden">
                                            <div
                                                className={
                                                    point.status === 'alarm'
                                                        ? 'h-full rounded-full bg-destructive'
                                                        : 'h-full rounded-full bg-primary/70'
                                                }
                                                style={{ width: `${percent(point)}%` }}
                                            />
                                        </div>
                                    </div>
                                ))}
                            </CardContent>
                        </Card>
                    ))}
                </div>
            )}
        </div>
    );
}
