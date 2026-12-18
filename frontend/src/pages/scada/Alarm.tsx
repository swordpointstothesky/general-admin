import { useEffect, useState } from 'react';
import { toast } from 'sonner';
import api from '@/api';
import { DataTable } from '@/components/DataTable';
import type { ColumnConfig } from '@/components/DataTable';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
} from '@/components/ui/select';
import { usePermission } from '@/contexts/PermissionContext';
import { useSystem, ALL_SYSTEM_ID } from '@/contexts/SystemContext';
import { Search, RefreshCw, Loader2 } from 'lucide-react';

interface Alarm {
    id: number;
    pointId: number;
    pointName: string;
    equipmentId: number;
    equipmentName: string;
    level: string;
    message: string;
    status: string;
    occurTime: string;
    ackUser: string | null;
    ackTime: string | null;
    clearTime: string | null;
    remark: string | null;
    createTime: string;
}

const levelMap: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' | 'outline' }> = {
    info: { label: '提示', variant: 'secondary' },
    warning: { label: '警告', variant: 'default' },
    critical: { label: '严重', variant: 'destructive' },
};

const statusMap: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' | 'outline' }> = {
    active: { label: '活动中', variant: 'destructive' },
    acknowledged: { label: '已确认', variant: 'default' },
    cleared: { label: '已清除', variant: 'outline' },
};

function LevelBadge({ level }: { level: string }) {
    const conf = levelMap[level] || { label: level, variant: 'secondary' as const };
    return <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>;
}

function StatusBadge({ status }: { status: string }) {
    const conf = statusMap[status] || { label: status, variant: 'secondary' as const };
    return <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>;
}

export default function ScadaAlarm() {
    const { hasPermission } = usePermission();
    const { currentSystem } = useSystem();
    const isAllSystems = currentSystem?.id === ALL_SYSTEM_ID;

    const canAck = !isAllSystems && hasPermission('scada:alarm:ack');
    const canClear = !isAllSystems && hasPermission('scada:alarm:clear');
    const canDelete = !isAllSystems && hasPermission('scada:alarm:delete');

    const [alarms, setAlarms] = useState<Alarm[]>([]);
    const [loading, setLoading] = useState(true);
    const [keyword, setKeyword] = useState('');
    const [level, setLevel] = useState('all');
    const [status, setStatus] = useState('all');
    const [pagination, setPagination] = useState({ page: 1, pageSize: 10, total: 0 });
    const [acting, setActing] = useState<number | null>(null);

    const load = async () => {
        setLoading(true);
        try {
            const res = await api.get('/api/scada/alarms');
            setAlarms(res.data);
        } catch {
            toast.error('加载报警记录失败');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        load();
    }, []);

    const filtered = alarms.filter((a) => {
        if (level !== 'all' && a.level !== level) return false;
        if (status !== 'all' && a.status !== status) return false;
        if (!keyword) return true;
        const kw = keyword.toLowerCase();
        return (
            a.equipmentName.toLowerCase().includes(kw) ||
            a.pointName.toLowerCase().includes(kw) ||
            a.message.toLowerCase().includes(kw)
        );
    });

    const paged = filtered.slice(
        (pagination.page - 1) * pagination.pageSize,
        pagination.page * pagination.pageSize
    );

    const doAction = async (id: number, action: 'ack' | 'clear' | 'delete') => {
        setActing(id);
        try {
            if (action === 'delete') {
                await api.delete(`/api/scada/alarms/${id}`);
                toast.success('报警已删除');
            } else {
                await api.patch(`/api/scada/alarms/${id}/${action}`, {});
                toast.success(action === 'ack' ? '报警已确认' : '报警已清除');
            }
            await load();
        } catch (err: any) {
            toast.error(err.response?.data?.message || '操作失败');
        } finally {
            setActing(null);
        }
    };

    const columns: ColumnConfig<Alarm>[] = [
        {
            key: 'occurTime',
            title: '发生时间',
            width: '170px',
            sortable: true,
            render: (value) => String(value ?? '').replace('T', ' ').slice(0, 19),
        },
        { key: 'equipmentName', title: '设备', width: '140px' },
        { key: 'pointName', title: '监测点', width: '100px' },
        {
            key: 'level',
            title: '级别',
            width: '80px',
            render: (value) => <LevelBadge level={value} />,
        },
        {
            key: 'message',
            title: '报警内容',
            render: (value) => <span className="line-clamp-2">{String(value ?? '')}</span>,
        },
        {
            key: 'status',
            title: '状态',
            width: '90px',
            render: (value) => <StatusBadge status={value} />,
        },
        {
            key: 'ackUser',
            title: '处理人',
            width: '100px',
            render: (value) => value || '-',
        },
    ];

    return (
        <div className="flex flex-col h-full gap-3">
            <div className="rounded-lg bg-background p-4 shrink-0">
                <div className="flex flex-wrap items-center gap-3">
                    <div className="relative w-56">
                        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
                        <Input
                            placeholder="搜索设备 / 监测点 / 内容..."
                            value={keyword}
                            onChange={(e) => {
                                setKeyword(e.target.value);
                                setPagination((p) => ({ ...p, page: 1 }));
                            }}
                            className="h-10 pl-9"
                        />
                    </div>

                    <Select
                        value={level}
                        onValueChange={(v) => {
                            setLevel(v ?? 'all');
                            setPagination((p) => ({ ...p, page: 1 }));
                        }}
                    >
                        <SelectTrigger className="h-10 w-32">
                            <span className="flex-1 text-left">
                                {level === 'all' ? '全部级别' : levelMap[level]?.label}
                            </span>
                        </SelectTrigger>
                        <SelectContent>
                            <SelectItem value="all">全部级别</SelectItem>
                            <SelectItem value="info">提示</SelectItem>
                            <SelectItem value="warning">警告</SelectItem>
                            <SelectItem value="critical">严重</SelectItem>
                        </SelectContent>
                    </Select>

                    <Select
                        value={status}
                        onValueChange={(v) => {
                            setStatus(v ?? 'all');
                            setPagination((p) => ({ ...p, page: 1 }));
                        }}
                    >
                        <SelectTrigger className="h-10 w-32">
                            <span className="flex-1 text-left">
                                {status === 'all' ? '全部状态' : statusMap[status]?.label}
                            </span>
                        </SelectTrigger>
                        <SelectContent>
                            <SelectItem value="all">全部状态</SelectItem>
                            <SelectItem value="active">活动中</SelectItem>
                            <SelectItem value="acknowledged">已确认</SelectItem>
                            <SelectItem value="cleared">已清除</SelectItem>
                        </SelectContent>
                    </Select>

                    <Button className="h-10" onClick={load}>查询</Button>
                    <Button
                        variant="outline"
                        className="h-10"
                        onClick={() => {
                            setKeyword('');
                            setLevel('all');
                            setStatus('all');
                            setPagination((p) => ({ ...p, page: 1 }));
                        }}
                    >
                        重置
                    </Button>
                    {isAllSystems && (
                        <span className="ml-auto text-sm text-muted-foreground">
                            当前为「全部系统」汇总视图，切换到具体系统后可处理报警
                        </span>
                    )}
                </div>
            </div>

            <div className="flex-1 overflow-hidden mb-4">
                <DataTable
                    columns={columns}
                    data={paged}
                    loading={loading}
                    rowKey="id"
                    showIndex
                    indexOffset={(pagination.page - 1) * pagination.pageSize}
                    sortField="occurTime"
                    sortOrder="desc"
                    pagination={{
                        page: pagination.page,
                        pageSize: pagination.pageSize,
                        total: filtered.length,
                        onPageChange: (page, pageSize) => setPagination({ page, pageSize, total: filtered.length }),
                    }}
                    emptyText="暂无报警记录"
                    toolbarRight={
                        <Button size="icon" variant="ghost" className="h-8 w-8" onClick={load} title="刷新">
                            <RefreshCw className="h-4 w-4" />
                        </Button>
                    }
                    actions={isAllSystems ? undefined : (record) => (
                        <>
                            {record.status === 'active' && canAck && (
                                <Button
                                    variant="ghost"
                                    size="sm"
                                    className="h-8 px-2 text-primary"
                                    disabled={acting === record.id}
                                    onClick={() => doAction(record.id, 'ack')}
                                >
                                    {acting === record.id && <Loader2 className="mr-1 h-3.5 w-3.5 animate-spin" />}
                                    确认
                                </Button>
                            )}
                            {record.status !== 'cleared' && canClear && (
                                <Button
                                    variant="ghost"
                                    size="sm"
                                    className="h-8 px-2"
                                    disabled={acting === record.id}
                                    onClick={() => doAction(record.id, 'clear')}
                                >
                                    清除
                                </Button>
                            )}
                            {canDelete && (
                                <Button
                                    variant="ghost"
                                    size="sm"
                                    className="text-destructive h-8 px-2"
                                    disabled={acting === record.id}
                                    onClick={() => doAction(record.id, 'delete')}
                                >
                                    删除
                                </Button>
                            )}
                        </>
                    )}
                    actionsWidth="180px"
                />
            </div>
        </div>
    );
}
