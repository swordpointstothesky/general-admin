import { useEffect, useState } from 'react';
import api from '@/api';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Loader2, ClipboardList, Cpu, Gauge, CalendarClock, Wrench, RefreshCw } from 'lucide-react';
import {
    LineChart,
    Line,
    XAxis,
    YAxis,
    CartesianGrid,
    Tooltip,
    ResponsiveContainer,
    PieChart,
    Pie,
    Cell,
    Legend,
} from 'recharts';

interface DailyStat {
    date: string;
    quantity: number;
}

interface WorkOrderBrief {
    id: number;
    orderNo: string;
    productName: string;
    planQty: number;
    completedQty: number;
    status: string;
}

interface MesDashboard {
    workOrderTotal: number;
    workOrderPending: number;
    workOrderProducing: number;
    workOrderCompleted: number;
    equipmentTotal: number;
    equipmentRunning: number;
    equipmentStopped: number;
    equipmentMaintenance: number;
    planQtyTotal: number;
    completedQtyTotal: number;
    passRate: number;
    inspectTotal: number;
    qualifiedTotal: number;
    todayReportQty: number;
    scheduleUpcoming: number;
    maintenanceDue: number;
    reportTrend: DailyStat[];
    recentWorkOrders: WorkOrderBrief[];
}

const statusMap: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' | 'outline' }> = {
    pending: { label: '待生产', variant: 'secondary' },
    producing: { label: '生产中', variant: 'default' },
    completed: { label: '已完工', variant: 'outline' },
    cancelled: { label: '已取消', variant: 'destructive' },
};

const PIE_COLORS = ['#10b981', '#6366f1', '#f59e0b', '#ef4444'];

export default function MesDashboardPage() {
    const [data, setData] = useState<MesDashboard | null>(null);
    const [loading, setLoading] = useState(true);

    const load = async () => {
        setLoading(true);
        try {
            const res = await api.get('/api/mes/dashboard');
            setData(res.data);
        } catch {
            // 错误提示由全局拦截器处理
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        load();
    }, []);

    const cards = [
        {
            title: '生产工单',
            value: String(data?.workOrderTotal ?? 0),
            desc: `待生产 ${data?.workOrderPending ?? 0} · 生产中 ${data?.workOrderProducing ?? 0} · 已完工 ${data?.workOrderCompleted ?? 0}`,
            icon: ClipboardList,
        },
        {
            title: '设备运行',
            value: `${data?.equipmentRunning ?? 0} / ${data?.equipmentTotal ?? 0}`,
            desc: `停机 ${data?.equipmentStopped ?? 0} · 保养 ${data?.equipmentMaintenance ?? 0}`,
            icon: Cpu,
        },
        {
            title: '质检合格率',
            value: `${Number(data?.passRate ?? 0).toFixed(1)}%`,
            desc: `检验 ${data?.inspectTotal ?? 0} · 合格 ${data?.qualifiedTotal ?? 0}`,
            icon: Gauge,
        },
        {
            title: '今日报工',
            value: String(data?.todayReportQty ?? 0),
            desc: `在排产 ${data?.scheduleUpcoming ?? 0} 项 · 待保养 ${data?.maintenanceDue ?? 0} 项`,
            icon: CalendarClock,
        },
    ];

    const equipmentPie = [
        { name: '运行中', value: data?.equipmentRunning ?? 0 },
        { name: '停机', value: data?.equipmentStopped ?? 0 },
        { name: '保养中', value: data?.equipmentMaintenance ?? 0 },
        { name: '其他', value: Math.max(0, (data?.equipmentTotal ?? 0) - (data?.equipmentRunning ?? 0) - (data?.equipmentStopped ?? 0) - (data?.equipmentMaintenance ?? 0)) },
    ].filter((x) => x.value > 0);

    if (loading) {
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
                    <h1 className="text-lg font-semibold">生产看板</h1>
                    <p className="text-sm text-muted-foreground">工单、设备、质量与报工实时概览</p>
                </div>
                <Button variant="outline" size="sm" onClick={load}>
                    <RefreshCw className="mr-1.5 h-4 w-4" />
                    刷新
                </Button>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4">
                {cards.map((card) => {
                    const Icon = card.icon;
                    return (
                        <Card key={card.title}>
                            <CardHeader className="flex flex-row items-center justify-between pb-2">
                                <CardTitle className="text-sm font-medium text-muted-foreground">{card.title}</CardTitle>
                                <Icon className="h-4 w-4 text-muted-foreground" />
                            </CardHeader>
                            <CardContent>
                                <div className="text-2xl font-semibold">{card.value}</div>
                                <p className="text-xs text-muted-foreground mt-1">{card.desc}</p>
                            </CardContent>
                        </Card>
                    );
                })}
            </div>

            <div className="grid grid-cols-1 xl:grid-cols-3 gap-4">
                <Card className="xl:col-span-2">
                    <CardHeader>
                        <CardTitle className="text-base">近 7 天报工数量</CardTitle>
                    </CardHeader>
                    <CardContent className="h-[300px]">
                        <ResponsiveContainer width="100%" height="100%">
                            <LineChart data={data?.reportTrend ?? []} margin={{ top: 8, right: 16, left: 0, bottom: 0 }}>
                                <CartesianGrid strokeDasharray="3 3" stroke="hsl(var(--border))" />
                                <XAxis dataKey="date" tick={{ fontSize: 12 }} />
                                <YAxis tick={{ fontSize: 12 }} allowDecimals={false} />
                                <Tooltip />
                                <Line
                                    type="monotone"
                                    dataKey="quantity"
                                    name="报工数量"
                                    stroke="#6366f1"
                                    strokeWidth={2}
                                    dot={{ r: 3 }}
                                />
                            </LineChart>
                        </ResponsiveContainer>
                    </CardContent>
                </Card>

                <Card>
                    <CardHeader>
                        <CardTitle className="text-base">设备状态分布</CardTitle>
                    </CardHeader>
                    <CardContent className="h-[300px]">
                        {equipmentPie.length === 0 ? (
                            <p className="text-sm text-muted-foreground text-center pt-16">暂无设备数据</p>
                        ) : (
                            <ResponsiveContainer width="100%" height="100%">
                                <PieChart>
                                    <Pie
                                        data={equipmentPie}
                                        dataKey="value"
                                        nameKey="name"
                                        cx="50%"
                                        cy="50%"
                                        outerRadius={90}
                                    >
                                        {equipmentPie.map((_entry, index) => (
                                            <Cell key={index} fill={PIE_COLORS[index % PIE_COLORS.length]} />
                                        ))}
                                    </Pie>
                                    <Tooltip />
                                    <Legend />
                                </PieChart>
                            </ResponsiveContainer>
                        )}
                    </CardContent>
                </Card>
            </div>

            <Card>
                <CardHeader className="flex flex-row items-center justify-between">
                    <CardTitle className="text-base">最近工单</CardTitle>
                    <div className="flex items-center gap-3 text-sm text-muted-foreground">
                        <span className="flex items-center gap-1">
                            <Wrench className="h-4 w-4" />
                            待保养 {data?.maintenanceDue ?? 0} 项
                        </span>
                        <span>
                            总计划 {data?.planQtyTotal ?? 0} · 已完成 {data?.completedQtyTotal ?? 0}
                        </span>
                    </div>
                </CardHeader>
                <CardContent>
                    <div className="border rounded-lg overflow-hidden">
                        <table className="w-full text-sm">
                            <thead className="bg-muted/50">
                                <tr>
                                    <th className="text-left px-4 py-2 font-medium">工单号</th>
                                    <th className="text-left px-4 py-2 font-medium">产品</th>
                                    <th className="text-left px-4 py-2 font-medium w-28">计划数量</th>
                                    <th className="text-left px-4 py-2 font-medium w-28">完成数量</th>
                                    <th className="text-left px-4 py-2 font-medium w-28">进度</th>
                                    <th className="text-left px-4 py-2 font-medium w-28">状态</th>
                                </tr>
                            </thead>
                            <tbody>
                                {(data?.recentWorkOrders ?? []).length === 0 && (
                                    <tr>
                                        <td colSpan={6} className="text-center text-muted-foreground py-10">
                                            暂无生产工单
                                        </td>
                                    </tr>
                                )}
                                {(data?.recentWorkOrders ?? []).map((wo) => {
                                    const percent = wo.planQty > 0
                                        ? Math.min(100, Math.round((wo.completedQty / wo.planQty) * 100))
                                        : 0;
                                    const conf = statusMap[wo.status] || { label: wo.status, variant: 'secondary' as const };
                                    return (
                                        <tr key={wo.id} className="border-t">
                                            <td className="px-4 py-2">{wo.orderNo}</td>
                                            <td className="px-4 py-2">{wo.productName}</td>
                                            <td className="px-4 py-2">{wo.planQty}</td>
                                            <td className="px-4 py-2">{wo.completedQty}</td>
                                            <td className="px-4 py-2">
                                                <div className="flex items-center gap-2">
                                                    <div className="h-1.5 w-16 rounded-full bg-muted overflow-hidden">
                                                        <div className="h-full rounded-full bg-primary" style={{ width: `${percent}%` }} />
                                                    </div>
                                                    <span className="text-muted-foreground">{percent}%</span>
                                                </div>
                                            </td>
                                            <td className="px-4 py-2">
                                                <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>
                                            </td>
                                        </tr>
                                    );
                                })}
                            </tbody>
                        </table>
                    </div>
                </CardContent>
            </Card>
        </div>
    );
}
