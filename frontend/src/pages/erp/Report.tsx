import { useEffect, useState } from 'react';
import api from '@/api';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Loader2, Package, Wallet, Boxes, Users, RefreshCw } from 'lucide-react';
import {
    BarChart,
    Bar,
    XAxis,
    YAxis,
    CartesianGrid,
    Tooltip,
    Legend,
    ResponsiveContainer,
} from 'recharts';

interface MonthlyStat {
    month: string;
    amount: number;
    count: number;
}

interface TopMaterial {
    name: string;
    stockQty: number;
    amount: number;
}

interface ErpReport {
    monthlyPurchases: MonthlyStat[];
    monthlySales: MonthlyStat[];
    inventoryTotalQty: number;
    inventoryTotalAmount: number;
    materialCount: number;
    customerCount: number;
    supplierCount: number;
    topMaterials: TopMaterial[];
}

export default function ErpReportPage() {
    const [report, setReport] = useState<ErpReport | null>(null);
    const [loading, setLoading] = useState(true);

    const load = async () => {
        setLoading(true);
        try {
            const res = await api.get('/api/erp/reports/summary');
            setReport(res.data);
        } catch {
            // 错误提示由全局拦截器处理
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        load();
    }, []);

    const monthly = (report?.monthlyPurchases ?? []).map((m, index) => ({
        month: m.month,
        purchase: m.amount,
        sales: report?.monthlySales[index]?.amount ?? 0,
    }));

    const cards = [
        {
            title: '库存总量',
            value: Number(report?.inventoryTotalQty ?? 0).toLocaleString(),
            icon: Boxes,
            desc: '所有物料当前库存合计',
        },
        {
            title: '库存金额',
            value: `¥${Number(report?.inventoryTotalAmount ?? 0).toLocaleString()}`,
            icon: Wallet,
            desc: '按物料单价估算的库存价值',
        },
        {
            title: '物料种类',
            value: String(report?.materialCount ?? 0),
            icon: Package,
            desc: `客户 ${report?.customerCount ?? 0} 家 · 供应商 ${report?.supplierCount ?? 0} 家`,
        },
        {
            title: '近 6 个月订单',
            value: String(
                (report?.monthlyPurchases ?? []).reduce((sum, m) => sum + m.count, 0) +
                (report?.monthlySales ?? []).reduce((sum, m) => sum + m.count, 0)
            ),
            icon: Users,
            desc: '采购订单与销售订单合计',
        },
    ];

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
                    <h1 className="text-lg font-semibold">报表分析</h1>
                    <p className="text-sm text-muted-foreground">采购、销售与库存经营概览</p>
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
                        <CardTitle className="text-base">近 6 个月采购 / 销售金额</CardTitle>
                    </CardHeader>
                    <CardContent className="h-[320px]">
                        <ResponsiveContainer width="100%" height="100%">
                            <BarChart data={monthly} margin={{ top: 8, right: 16, left: 0, bottom: 0 }}>
                                <CartesianGrid strokeDasharray="3 3" stroke="hsl(var(--border))" />
                                <XAxis dataKey="month" tick={{ fontSize: 12 }} />
                                <YAxis tick={{ fontSize: 12 }} />
                                <Tooltip formatter={(value: any) => `¥${Number(value ?? 0).toFixed(2)}`} />
                                <Legend />
                                <Bar dataKey="purchase" name="采购金额" fill="#6366f1" radius={[4, 4, 0, 0]} />
                                <Bar dataKey="sales" name="销售金额" fill="#10b981" radius={[4, 4, 0, 0]} />
                            </BarChart>
                        </ResponsiveContainer>
                    </CardContent>
                </Card>

                <Card>
                    <CardHeader>
                        <CardTitle className="text-base">库存价值 Top 物料</CardTitle>
                    </CardHeader>
                    <CardContent className="space-y-3">
                        {(report?.topMaterials ?? []).length === 0 && (
                            <p className="text-sm text-muted-foreground py-6 text-center">暂无物料数据</p>
                        )}
                        {(report?.topMaterials ?? []).map((item, index) => {
                            const max = Math.max(...(report?.topMaterials ?? []).map((m) => m.amount), 1);
                            const percent = Math.max(4, (item.amount / max) * 100);
                            return (
                                <div key={item.name} className="space-y-1">
                                    <div className="flex items-center justify-between text-sm">
                                        <span className="flex items-center gap-2">
                                            <Badge variant="outline" className="font-normal w-6 justify-center">
                                                {index + 1}
                                            </Badge>
                                            {item.name}
                                        </span>
                                        <span className="text-muted-foreground">¥{item.amount.toFixed(2)}</span>
                                    </div>
                                    <div className="h-2 rounded-full bg-muted overflow-hidden">
                                        <div className="h-full rounded-full bg-primary/70" style={{ width: `${percent}%` }} />
                                    </div>
                                </div>
                            );
                        })}
                    </CardContent>
                </Card>
            </div>
        </div>
    );
}
