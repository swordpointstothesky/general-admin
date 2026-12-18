import { useEffect, useState } from 'react';
import { toast } from 'sonner';
import api from '@/api';
import { CrudPage } from '@/components/CrudPage';
import type { ColumnConfig } from '@/components/DataTable';
import type { FormField } from '@/components/EntityFormDialog';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';

interface Equipment {
    id: number;
    code: string;
    name: string;
    productionLine: string | null;
    status: string;
    remark: string | null;
    createTime: string;
}

const statusMap: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' | 'outline' }> = {
    running: { label: '运行中', variant: 'default' },
    stopped: { label: '已停机', variant: 'secondary' },
    maintenance: { label: '维修中', variant: 'destructive' },
};

function StatusBadge({ status }: { status: string }) {
    const conf = statusMap[status] || { label: status, variant: 'secondary' as const };
    return <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>;
}

export default function EquipmentPage() {
    const [runningCount, setRunningCount] = useState(0);

    const loadStats = () => {
        api.get('/api/mes/equipment').then((res) => {
            setRunningCount(res.data.filter((e: Equipment) => e.status === 'running').length);
        }).catch(() => { });
    };

    useEffect(() => {
        loadStats();
    }, []);

    const changeStatus = async (equipment: Equipment, status: string, refresh: () => void) => {
        try {
            await api.put(`/api/mes/equipment/${equipment.id}`, {
                code: equipment.code,
                name: equipment.name,
                productionLine: equipment.productionLine,
                status,
                remark: equipment.remark,
            });
            toast.success('设备状态已更新');
            refresh();
            loadStats();
        } catch (err: any) {
            toast.error(err.response?.data?.message || '操作失败');
        }
    };

    const columns: ColumnConfig<Equipment>[] = [
        { key: 'code', title: '设备编码', width: '140px', sortable: true },
        { key: 'name', title: '设备名称', sortable: true },
        { key: 'productionLine', title: '所属产线' },
        {
            key: 'status',
            title: '状态',
            width: '100px',
            render: (value) => <StatusBadge status={value} />,
        },
        { key: 'remark', title: '备注' },
        {
            key: 'createTime',
            title: '创建时间',
            width: '160px',
            render: (value) => String(value ?? '').slice(0, 10),
        },
    ];

    const fields: FormField[] = [
        { key: 'code', label: '设备编码', required: true, placeholder: '如 EQ001' },
        { key: 'name', label: '设备名称', required: true },
        { key: 'productionLine', label: '所属产线' },
        {
            key: 'status',
            label: '状态',
            type: 'select',
            options: Object.entries(statusMap).map(([value, conf]) => ({ label: conf.label, value })),
        },
        { key: 'remark', label: '备注', type: 'textarea' },
    ];

    return (
        <CrudPage<Equipment>
            entityName="设备"
            apiPath="/api/mes/equipment"
            permissionPrefix="mes:equipment"
            columns={columns}
            fields={fields}
            defaultValues={{ status: 'stopped' }}
            createText="新增设备"
            emptyText="暂无设备"
            onMutated={loadStats}
            toolbarExtra={() => (
                <span className="text-sm text-muted-foreground ml-2">
                    运行中设备：<strong className="text-foreground">{runningCount}</strong> 台
                </span>
            )}
            extraActions={(record, refresh) => (
                <>
                    {record.status !== 'running' && (
                        <Button
                            variant="ghost"
                            size="sm"
                            className="h-8 px-2 text-primary"
                            onClick={() => changeStatus(record, 'running', refresh)}
                        >
                            运行
                        </Button>
                    )}
                    {record.status === 'running' && (
                        <Button
                            variant="ghost"
                            size="sm"
                            className="h-8 px-2"
                            onClick={() => changeStatus(record, 'stopped', refresh)}
                        >
                            停机
                        </Button>
                    )}
                    {record.status !== 'maintenance' && (
                        <Button
                            variant="ghost"
                            size="sm"
                            className="h-8 px-2 text-muted-foreground"
                            onClick={() => changeStatus(record, 'maintenance', refresh)}
                        >
                            维修
                        </Button>
                    )}
                </>
            )}
        />
    );
}
