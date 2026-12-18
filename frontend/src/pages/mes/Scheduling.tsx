import { useEffect, useState } from 'react';
import api from '@/api';
import { CrudPage } from '@/components/CrudPage';
import type { ColumnConfig } from '@/components/DataTable';
import type { FormField } from '@/components/EntityFormDialog';
import { Badge } from '@/components/ui/badge';

interface Schedule {
    id: number;
    workOrderId: number;
    workOrderNo: string;
    productName: string;
    equipmentId: number | null;
    equipmentName: string | null;
    planStart: string;
    planEnd: string;
    status: string;
    remark: string | null;
    createTime: string;
}

interface WorkOrderOption {
    id: number;
    orderNo: string;
    productName: string;
}

interface EquipmentOption {
    id: number;
    name: string;
}

const statusMap: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' | 'outline' }> = {
    planned: { label: '已计划', variant: 'secondary' },
    running: { label: '执行中', variant: 'default' },
    finished: { label: '已完成', variant: 'outline' },
    cancelled: { label: '已取消', variant: 'destructive' },
};

function StatusBadge({ status }: { status: string }) {
    const conf = statusMap[status] || { label: status, variant: 'secondary' as const };
    return <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>;
}

export default function Scheduling() {
    const [workOrders, setWorkOrders] = useState<WorkOrderOption[]>([]);
    const [equipments, setEquipments] = useState<EquipmentOption[]>([]);

    useEffect(() => {
        api.get('/api/mes/work-orders').then((res) => setWorkOrders(res.data)).catch(() => { });
        api.get('/api/mes/equipment').then((res) => setEquipments(res.data)).catch(() => { });
    }, []);

    const columns: ColumnConfig<Schedule>[] = [
        { key: 'workOrderNo', title: '工单号', width: '180px' },
        { key: 'productName', title: '产品' },
        {
            key: 'equipmentName',
            title: '设备',
            width: '140px',
            render: (value) => value || '-',
        },
        {
            key: 'planStart',
            title: '计划开始',
            width: '120px',
            render: (value) => String(value ?? '').slice(0, 10),
        },
        {
            key: 'planEnd',
            title: '计划结束',
            width: '120px',
            render: (value) => String(value ?? '').slice(0, 10),
        },
        {
            key: 'status',
            title: '状态',
            width: '100px',
            render: (value) => <StatusBadge status={value} />,
        },
        { key: 'remark', title: '备注' },
    ];

    const fields: FormField[] = [
        {
            key: 'workOrderId',
            label: '生产工单',
            type: 'select',
            required: true,
            options: workOrders.map((w) => ({ label: `${w.orderNo}（${w.productName}）`, value: w.id })),
        },
        {
            key: 'equipmentId',
            label: '生产设备',
            type: 'select',
            options: equipments.map((e) => ({ label: e.name, value: e.id })),
        },
        { key: 'planStart', label: '计划开始', type: 'date', required: true },
        { key: 'planEnd', label: '计划结束', type: 'date', required: true },
        {
            key: 'status',
            label: '状态',
            type: 'select',
            options: Object.entries(statusMap).map(([value, conf]) => ({ label: conf.label, value })),
        },
        { key: 'remark', label: '备注', type: 'textarea' },
    ];

    return (
        <CrudPage<Schedule>
            entityName="排产计划"
            apiPath="/api/mes/schedules"
            permissionPrefix="mes:scheduling"
            columns={columns}
            fields={fields}
            defaultValues={{
                status: 'planned',
                planStart: new Date().toISOString().slice(0, 10),
                planEnd: new Date().toISOString().slice(0, 10),
            }}
            createText="新增排产"
            emptyText="暂无排产计划"
        />
    );
}
