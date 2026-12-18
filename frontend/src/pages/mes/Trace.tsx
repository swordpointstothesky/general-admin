import { CrudPage } from '@/components/CrudPage';
import type { ColumnConfig } from '@/components/DataTable';
import type { FormField } from '@/components/EntityFormDialog';
import { Badge } from '@/components/ui/badge';

interface QualityRecord {
    id: number;
    workOrderNo: string;
    productName: string;
    inspectQty: number;
    qualifiedQty: number;
    defectQty: number;
    result: string;
    inspector: string | null;
    inspectDate: string;
    remark: string | null;
}

const resultMap: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' | 'outline' }> = {
    pass: { label: '合格', variant: 'default' },
    fail: { label: '不合格', variant: 'destructive' },
};

export default function Trace() {
    const columns: ColumnConfig<QualityRecord>[] = [
        { key: 'workOrderNo', title: '工单号', width: '180px', sortable: true },
        { key: 'productName', title: '产品名称' },
        { key: 'inspectQty', title: '检验数量', width: '100px' },
        { key: 'qualifiedQty', title: '合格数量', width: '100px' },
        { key: 'defectQty', title: '不良数量', width: '100px' },
        {
            key: 'result',
            title: '检验结果',
            width: '100px',
            render: (value) => {
                const conf = resultMap[value] || { label: value, variant: 'secondary' as const };
                return <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>;
            },
        },
        { key: 'inspector', title: '检验员', width: '110px' },
        {
            key: 'inspectDate',
            title: '检验日期',
            width: '120px',
            render: (value) => String(value ?? '').slice(0, 10),
        },
        { key: 'remark', title: '备注' },
    ];

    const fields: FormField[] = [
        { key: 'workOrderNo', label: '工单号', required: true, placeholder: '请输入关联工单号' },
        { key: 'productName', label: '产品名称', required: true },
        { key: 'inspectQty', label: '检验数量', type: 'number', required: true },
        { key: 'qualifiedQty', label: '合格数量', type: 'number' },
        { key: 'defectQty', label: '不良数量', type: 'number' },
        {
            key: 'result',
            label: '检验结果',
            type: 'select',
            options: [
                { label: '合格', value: 'pass' },
                { label: '不合格', value: 'fail' },
            ],
        },
        { key: 'inspector', label: '检验员' },
        { key: 'inspectDate', label: '检验日期', type: 'date' },
        { key: 'remark', label: '备注', type: 'textarea' },
    ];

    return (
        <CrudPage<QualityRecord>
            entityName="质检记录"
            apiPath="/api/mes/quality-records"
            permissionPrefix="mes:trace"
            columns={columns}
            fields={fields}
            defaultValues={{
                inspectQty: 1,
                qualifiedQty: 0,
                defectQty: 0,
                result: 'pass',
                inspectDate: new Date().toISOString().slice(0, 10),
            }}
            createText="新增质检记录"
            emptyText="暂无质检记录"
        />
    );
}
