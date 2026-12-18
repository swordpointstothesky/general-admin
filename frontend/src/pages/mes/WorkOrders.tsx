import { toast } from 'sonner';
import api from '@/api';
import { CrudPage } from '@/components/CrudPage';
import type { ColumnConfig } from '@/components/DataTable';
import type { FormField } from '@/components/EntityFormDialog';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';

interface WorkOrder {
    id: number;
    orderNo: string;
    productName: string;
    planQty: number;
    completedQty: number;
    status: string;
    planStart: string | null;
    planEnd: string | null;
    remark: string | null;
}

const statusMap: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' | 'outline' }> = {
    pending: { label: '待生产', variant: 'secondary' },
    producing: { label: '生产中', variant: 'default' },
    completed: { label: '已完工', variant: 'outline' },
    cancelled: { label: '已取消', variant: 'destructive' },
};

function StatusBadge({ status }: { status: string }) {
    const conf = statusMap[status] || { label: status, variant: 'secondary' as const };
    return <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>;
}

export default function WorkOrders() {
    const changeStatus = async (id: number, status: string, refresh: () => void) => {
        try {
            await api.patch(`/api/mes/work-orders/${id}/status`, { status });
            toast.success('状态已更新');
            refresh();
        } catch (err: any) {
            toast.error(err.response?.data?.message || '操作失败');
        }
    };

    const columns: ColumnConfig<WorkOrder>[] = [
        { key: 'orderNo', title: '工单号', width: '180px', sortable: true },
        { key: 'productName', title: '产品名称' },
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
        {
            key: 'status',
            title: '状态',
            width: '100px',
            render: (value) => <StatusBadge status={value} />,
        },
        {
            key: 'planStart',
            title: '计划开始',
            width: '120px',
            render: (value) => (value ? String(value).slice(0, 10) : '-'),
        },
        {
            key: 'planEnd',
            title: '计划结束',
            width: '120px',
            render: (value) => (value ? String(value).slice(0, 10) : '-'),
        },
        { key: 'remark', title: '备注' },
    ];

    const fields: FormField[] = [
        { key: 'orderNo', label: '工单号', placeholder: '留空自动生成' },
        { key: 'productName', label: '产品名称', required: true },
        { key: 'planQty', label: '计划数量', type: 'number', required: true },
        { key: 'completedQty', label: '完成数量', type: 'number' },
        {
            key: 'status',
            label: '状态',
            type: 'select',
            options: Object.entries(statusMap).map(([value, conf]) => ({ label: conf.label, value })),
        },
        { key: 'planStart', label: '计划开始日期', type: 'date' },
        { key: 'planEnd', label: '计划结束日期', type: 'date' },
        { key: 'remark', label: '备注', type: 'textarea' },
    ];

    return (
        <CrudPage<WorkOrder>
            entityName="生产工单"
            apiPath="/api/mes/work-orders"
            permissionPrefix="mes:workorder"
            columns={columns}
            fields={fields}
            defaultValues={{ planQty: 1, completedQty: 0, status: 'pending' }}
            createText="新增工单"
            emptyText="暂无生产工单"
            editDisabled={(record) => record.status === 'completed'}
            deleteDisabled={(record) => record.status === 'completed'}
            extraActions={(record, refresh) => (
                <>
                    {record.status === 'pending' && (
                        <Button
                            variant="ghost"
                            size="sm"
                            className="h-8 px-2 text-primary"
                            onClick={() => changeStatus(record.id, 'producing', refresh)}
                        >
                            开工
                        </Button>
                    )}
                    {record.status === 'producing' && (
                        <Button
                            variant="ghost"
                            size="sm"
                            className="h-8 px-2 text-primary"
                            onClick={() => changeStatus(record.id, 'completed', refresh)}
                        >
                            完工
                        </Button>
                    )}
                    {(record.status === 'pending' || record.status === 'producing') && (
                        <Button
                            variant="ghost"
                            size="sm"
                            className="h-8 px-2 text-muted-foreground"
                            onClick={() => changeStatus(record.id, 'cancelled', refresh)}
                        >
                            取消
                        </Button>
                    )}
                </>
            )}
        />
    );
}
