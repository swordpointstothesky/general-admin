import { useEffect, useState } from 'react';
import { toast } from 'sonner';
import api from '@/api';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
} from '@/components/ui/select';
import { Loader2, RefreshCw } from 'lucide-react';
import {
    LineChart,
    Line,
    XAxis,
    YAxis,
    CartesianGrid,
    Tooltip,
    ResponsiveContainer,
} from 'recharts';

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
}

interface HistoryRecord {
    id: number;
    pointId: number;
    pointName: string;
    equipmentName: string;
    value: number;
    recordTime: string;
}

const hourOptions = [
    { label: '最近 1 小时', value: 1 },
    { label: '最近 6 小时', value: 6 },
    { label: '最近 24 小时', value: 24 },
    { label: '最近 3 天', value: 72 },
];

export default function ScadaHistory() {
    const [points, setPoints] = useState<Point[]>([]);
    const [pointId, setPointId] = useState<number | null>(null);
    const [hours, setHours] = useState(24);
    const [records, setRecords] = useState<HistoryRecord[]>([]);
    const [loading, setLoading] = useState(false);
    const [initLoading, setInitLoading] = useState(true);

    const loadPoints = async () => {
        setInitLoading(true);
        try {
            const res = await api.get('/api/scada/points');
            setPoints(res.data);
            if (res.data.length > 0) {
                setPointId((prev) => prev ?? res.data[0].id);
            }
        } catch {
            toast.error('加载监测点失败');
        } finally {
            setInitLoading(false);
        }
    };

    const loadHistory = async (pid: number, h: number) => {
        setLoading(true);
        try {
            const res = await api.get('/api/scada/history', { params: { pointId: pid, hours: h } });
            setRecords(res.data);
        } catch (err: any) {
            toast.error(err.response?.data?.message || '加载历史数据失败');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadPoints();
    }, []);

    useEffect(() => {
        if (pointId) loadHistory(pointId, hours);
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [pointId, hours]);

    const point = points.find((p) => p.id === pointId);

    const chartData = records.map((r) => {
        const d = new Date(r.recordTime);
        const pad = (n: number) => String(n).padStart(2, '0');
        const label = hours <= 6
            ? `${pad(d.getHours())}:${pad(d.getMinutes())}`
            : `${pad(d.getMonth() + 1)}-${pad(d.getDate())} ${pad(d.getHours())}:${pad(d.getMinutes())}`;
        return { time: label, value: r.value };
    });

    const values = records.map((r) => r.value);
    const min = values.length ? Math.min(...values) : 0;
    const max = values.length ? Math.max(...values) : 0;
    const avg = values.length ? values.reduce((a, b) => a + b, 0) / values.length : 0;

    if (initLoading) {
        return (
            <div className="flex items-center justify-center py-24">
                <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
        );
    }

    return (
        <div className="flex flex-col gap-4 p-1 overflow-y-auto">
            <div className="flex flex-wrap items-center justify-between gap-3">
                <div>
                    <h1 className="text-lg font-semibold">历史曲线</h1>
                    <p className="text-sm text-muted-foreground">查看监测点的历史趋势数据</p>
                </div>
                <div className="flex items-center gap-2">
                    <Select
                        value={pointId ? String(pointId) : ''}
                        onValueChange={(v) => setPointId(Number(v))}
                    >
                        <SelectTrigger className="h-10 w-64">
                            <span className={pointId ? 'flex-1 text-left truncate' : 'flex-1 text-left truncate text-muted-foreground'}>
                                {point ? `${point.equipmentName} / ${point.name}` : '请选择监测点'}
                            </span>
                        </SelectTrigger>
                        <SelectContent>
                            {points.map((p) => (
                                <SelectItem key={p.id} value={String(p.id)}>
                                    {p.equipmentName} / {p.name}（{p.unit}）
                                </SelectItem>
                            ))}
                        </SelectContent>
                    </Select>

                    <Select value={String(hours)} onValueChange={(v) => setHours(Number(v))}>
                        <SelectTrigger className="h-10 w-36">
                            <span className="flex-1 text-left">
                                {hourOptions.find((o) => o.value === hours)?.label}
                            </span>
                        </SelectTrigger>
                        <SelectContent>
                            {hourOptions.map((o) => (
                                <SelectItem key={o.value} value={String(o.value)}>{o.label}</SelectItem>
                            ))}
                        </SelectContent>
                    </Select>

                    <Button
                        variant="outline"
                        size="sm"
                        disabled={!pointId || loading}
                        onClick={() => pointId && loadHistory(pointId, hours)}
                    >
                        <RefreshCw className="mr-1.5 h-4 w-4" />
                        刷新
                    </Button>
                </div>
            </div>

            {points.length === 0 ? (
                <Card>
                    <CardContent className="py-16 text-center text-sm text-muted-foreground">
                        暂无监测点，请先打开「实时监控」或在 MES 中创建设备
                    </CardContent>
                </Card>
            ) : (
                <>
                    <div className="grid grid-cols-3 gap-4">
                        <Card>
                            <CardHeader className="pb-2">
                                <CardTitle className="text-sm font-medium text-muted-foreground">最小值</CardTitle>
                            </CardHeader>
                            <CardContent className="text-2xl font-semibold">
                                {min} <span className="text-sm font-normal text-muted-foreground">{point?.unit}</span>
                            </CardContent>
                        </Card>
                        <Card>
                            <CardHeader className="pb-2">
                                <CardTitle className="text-sm font-medium text-muted-foreground">平均值</CardTitle>
                            </CardHeader>
                            <CardContent className="text-2xl font-semibold">
                                {avg.toFixed(2)} <span className="text-sm font-normal text-muted-foreground">{point?.unit}</span>
                            </CardContent>
                        </Card>
                        <Card>
                            <CardHeader className="pb-2">
                                <CardTitle className="text-sm font-medium text-muted-foreground">最大值</CardTitle>
                            </CardHeader>
                            <CardContent className="text-2xl font-semibold">
                                {max} <span className="text-sm font-normal text-muted-foreground">{point?.unit}</span>
                            </CardContent>
                        </Card>
                    </div>

                    <Card>
                        <CardHeader>
                            <CardTitle className="text-base">
                                {point ? `${point.equipmentName} · ${point.name}（${point.unit}）` : '历史曲线'}
                                <span className="ml-2 text-xs text-muted-foreground font-normal">
                                    正常范围 {point?.minValue} ~ {point?.maxValue}
                                </span>
                            </CardTitle>
                        </CardHeader>
                        <CardContent className="h-[380px]">
                            {loading ? (
                                <div className="flex items-center justify-center h-full">
                                    <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
                                </div>
                            ) : chartData.length === 0 ? (
                                <div className="flex items-center justify-center h-full text-sm text-muted-foreground">
                                    暂无历史数据
                                </div>
                            ) : (
                                <ResponsiveContainer width="100%" height="100%">
                                    <LineChart data={chartData} margin={{ top: 8, right: 16, left: 0, bottom: 0 }}>
                                        <CartesianGrid strokeDasharray="3 3" stroke="hsl(var(--border))" />
                                        <XAxis dataKey="time" tick={{ fontSize: 12 }} minTickGap={24} />
                                        <YAxis tick={{ fontSize: 12 }} domain={['auto', 'auto']} />
                                        <Tooltip formatter={(value: any) => [`${value} ${point?.unit ?? ''}`, point?.name ?? '数值']} />
                                        <Line
                                            type="monotone"
                                            dataKey="value"
                                            name={point?.name}
                                            stroke="#6366f1"
                                            strokeWidth={2}
                                            dot={false}
                                        />
                                    </LineChart>
                                </ResponsiveContainer>
                            )}
                        </CardContent>
                    </Card>
                </>
            )}
        </div>
    );
}
