import { useEffect, useState } from 'react';
import api from '@/api';
import { CrudPage } from '@/components/CrudPage';
import type { ColumnConfig } from '@/components/DataTable';
import type { FormField } from '@/components/EntityFormDialog';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Badge } from '@/components/ui/badge';

interface Option {
    id: number;
    name: string;
}

interface WorkOrderOption {
    id: number;
    orderNo: string;
    productName: string;
}

interface ProcessDef {
    id: number;
    code: string;
    name: string;
    sortOrder: number;
    isActive: boolean;
    createTime: string;
}

interface WorkOrderProcess {
    id: number;
    workOrderId: number;
    workOrderNo: string;
    processName: string;
    planQty: number;
    completedQty: number;
    sortOrder: number;
    status: string;
    remark: string | null;
    createTime: string;
}

interface Report {
    id: number;
    workOrderId: number;
    workOrderNo: string;
    productName: string;
    processName: string;
    quantity: number;
    operator: string | null;
    reportTime: string;
    remark: string | null;
    createTime: string;
}

const processStatusMap: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' | 'outline' }> = {
    pending: { label: '待开始', variant: 'secondary' },
    producing: { label: '进行中', variant: 'default' },
    completed: { label: '已完成', variant: 'outline' },
};

function StatusBadge({ status }: { status: string }) {
    const conf = processStatusMap[status] || { label: status, variant: 'secondary' as const };
    return <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>;
}

// ==================== 工序定义 ====================
function ProcessDefTab() {
    const columns: ColumnConfig<ProcessDef>[] = [
        { key: 'code', title: '工序编码', width: '140px', sortable: true },
        { key: 'name', title: '工序名称', sortable: true },
        { key: 'sortOrder', title: '排序', width: '80px', sortable: true },
        {
            key: 'isActive',
            title: '启用',
            width: '80px',
            render: (value) => (
                <Badge variant={value ? 'default' : 'secondary'} className="font-normal">
                    {value ? '启用' : '停用'}
                </Badge>
            ),
        },
    ];

    const fields: FormField[] = [
        { key: 'code', label: '工序编码', required: true, placeholder: '如 OP10' },
        { key: 'name', label: '工序名称', required: true, placeholder: '如 下料 / 焊接 / 装配' },
        { key: 'sortOrder', label: '排序', type: 'number' },
        { key: 'isActive', label: '启用', type: 'switch' },
    ];

    return (
        <CrudPage<ProcessDef>
            entityName="工序"
            apiPath="/api/mes/processes"
            permissionPrefix="mes:process"
            columns={columns}
            fields={fields}
            defaultValues={{ sortOrder: 1, isActive: true }}
            createText="新增工序"
            emptyText="暂无工序定义"
        />
    );
}

// ==================== 工单工序 ====================
function WorkOrderProcessTab() {
    const [workOrders, setWorkOrders] = useState<WorkOrderOption[]>([]);
    const [processes, setProcesses] = useState<Option[]>([]);

    useEffect(() => {
        api.get('/api/mes/work-orders').then((res) => setWorkOrders(res.data)).catch(() => { });
        api.get('/api/mes/processes').then((res) => setProcesses(res.data)).catch(() => { });
    }, []);

    const columns: ColumnConfig<WorkOrderProcess>[] = [
        { key: 'workOrderNo', title: '工单号', width: '180px' },
        { key: 'processName', title: '工序' },
        { key: 'planQty', title: '计划数量', width: '100px', sortable: true },
        { key: 'completedQty', title: '完成数量', width: '100px', sortable: true },
        {
            key: 'progress',
            title: '进度',
            width: '90px',
            render: (_value, record) => {
                const percent = record.planQty > 0
                    ? Math.min(100, Math.round((record.completedQty / record.planQty) * 100))
                    : 0;
                return `${percent}%`;
            },
        },
        { key: 'sortOrder', title: '排序', width: '80px' },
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
            key: 'processName',
            label: '工序',
            type: 'select',
            required: true,
            options: processes.map((p) => ({ label: p.name, value: p.name })),
        },
        { key: 'planQty', label: '计划数量', type: 'number', required: true },
        { key: 'completedQty', label: '完成数量', type: 'number' },
        { key: 'sortOrder', label: '排序', type: 'number' },
        {
            key: 'status',
            label: '状态',
            type: 'select',
            options: Object.entries(processStatusMap).map(([value, conf]) => ({ label: conf.label, value })),
        },
        { key: 'remark', label: '备注', type: 'textarea' },
    ];

    return (
        <CrudPage<WorkOrderProcess>
            entityName="工单工序"
            apiPath="/api/mes/work-order-processes"
            permissionPrefix="mes:workorderprocess"
            columns={columns}
            fields={fields}
            defaultValues={{ planQty: 1, completedQty: 0, sortOrder: 1, status: 'pending' }}
            createText="新增工单工序"
            emptyText="暂无工单工序"
        />
    );
}

// ==================== 报工记录 ====================
function ReportTab() {
    const [workOrders, setWorkOrders] = useState<WorkOrderOption[]>([]);
    const [processes, setProcesses] = useState<Option[]>([]);

    useEffect(() => {
        api.get('/api/mes/work-orders').then((res) => setWorkOrders(res.data)).catch(() => { });
        api.get('/api/mes/processes').then((res) => setProcesses(res.data)).catch(() => { });
    }, []);

    const columns: ColumnConfig<Report>[] = [
        { key: 'workOrderNo', title: '工单号', width: '180px' },
        { key: 'productName', title: '产品' },
        { key: 'processName', title: '工序' },
        { key: 'quantity', title: '报工数量', width: '100px', sortable: true },
        { key: 'operator', title: '操作员', width: '110px' },
        {
            key: 'reportTime',
            title: '报工时间',
            width: '180px',
            render: (value) => String(value ?? '').replace('T', ' ').slice(0, 19),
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
            key: 'processName',
            label: '工序',
            type: 'select',
            required: true,
            options: processes.map((p) => ({ label: p.name, value: p.name })),
        },
        { key: 'quantity', label: '报工数量', type: 'number', required: true },
        { key: 'operator', label: '操作员' },
        { key: 'reportTime', label: '报工日期', type: 'date' },
        { key: 'remark', label: '备注', type: 'textarea' },
    ];

    return (
        <CrudPage<Report>
            entityName="报工记录"
            apiPath="/api/mes/reports"
            permissionPrefix="mes:report"
            columns={columns}
            fields={fields}
            defaultValues={{ quantity: 1 }}
            createText="提交报工"
            emptyText="暂无报工记录"
        />
    );
}

export default function ProcessReport() {
    return (
        <div className="flex flex-col h-full gap-3">
            <Tabs defaultValue="reports" className="flex-1 min-h-0 gap-3">
                <TabsList className="shrink-0">
                    <TabsTrigger value="reports">报工记录</TabsTrigger>
                    <TabsTrigger value="work-order-process">工单工序</TabsTrigger>
                    <TabsTrigger value="processes">工序定义</TabsTrigger>
                </TabsList>
                <TabsContent value="reports" className="min-h-0 overflow-hidden">
                    <ReportTab />
                </TabsContent>
                <TabsContent value="work-order-process" className="min-h-0 overflow-hidden">
                    <WorkOrderProcessTab />
                </TabsContent>
                <TabsContent value="processes" className="min-h-0 overflow-hidden">
                    <ProcessDefTab />
                </TabsContent>
            </Tabs>
        </div>
    );
}
