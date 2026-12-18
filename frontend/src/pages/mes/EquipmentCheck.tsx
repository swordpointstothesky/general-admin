import { useEffect, useState } from 'react';
import { toast } from 'sonner';
import api from '@/api';
import { CrudPage } from '@/components/CrudPage';
import type { ColumnConfig } from '@/components/DataTable';
import type { FormField } from '@/components/EntityFormDialog';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';

interface EquipmentOption {
    id: number;
    name: string;
}

interface CheckItem {
    id: number;
    equipmentId: number;
    equipmentName: string;
    name: string;
    standard: string | null;
    sortOrder: number;
    isActive: boolean;
    createTime: string;
}

interface CheckRecord {
    id: number;
    equipmentId: number;
    equipmentName: string;
    itemName: string;
    result: string;
    checker: string | null;
    checkTime: string;
    remark: string | null;
    createTime: string;
}

interface MaintenancePlan {
    id: number;
    equipmentId: number;
    equipmentName: string;
    cycleDays: number;
    lastDate: string | null;
    nextDate: string;
    status: string;
    remark: string | null;
    createTime: string;
}

const resultMap: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' | 'outline' }> = {
    normal: { label: '正常', variant: 'default' },
    abnormal: { label: '异常', variant: 'destructive' },
};

const planStatusMap: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' | 'outline' }> = {
    pending: { label: '待保养', variant: 'secondary' },
    done: { label: '已保养', variant: 'outline' },
    overdue: { label: '已逾期', variant: 'destructive' },
};

function ResultBadge({ status }: { status: string }) {
    const conf = resultMap[status] || { label: status, variant: 'secondary' as const };
    return <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>;
}

function PlanStatusBadge({ status }: { status: string }) {
    const conf = planStatusMap[status] || { label: status, variant: 'secondary' as const };
    return <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>;
}

// ==================== 点检项目 ====================
function CheckItemTab({ equipments }: { equipments: EquipmentOption[] }) {
    const columns: ColumnConfig<CheckItem>[] = [
        { key: 'equipmentName', title: '设备' },
        { key: 'name', title: '点检项目' },
        { key: 'standard', title: '点检标准' },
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
        {
            key: 'equipmentId',
            label: '设备',
            type: 'select',
            required: true,
            options: equipments.map((e) => ({ label: e.name, value: e.id })),
        },
        { key: 'name', label: '点检项目', required: true, placeholder: '如 油位 / 温度 / 异响' },
        { key: 'standard', label: '点检标准', placeholder: '如 油位在刻度线之间' },
        { key: 'sortOrder', label: '排序', type: 'number' },
        { key: 'isActive', label: '启用', type: 'switch' },
    ];

    return (
        <CrudPage<CheckItem>
            entityName="点检项目"
            apiPath="/api/mes/check-items"
            permissionPrefix="mes:check"
            columns={columns}
            fields={fields}
            defaultValues={{ sortOrder: 1, isActive: true }}
            createText="新增点检项目"
            emptyText="暂无点检项目"
        />
    );
}

// ==================== 点检记录 ====================
function CheckRecordTab({ equipments }: { equipments: EquipmentOption[] }) {
    const columns: ColumnConfig<CheckRecord>[] = [
        { key: 'equipmentName', title: '设备' },
        { key: 'itemName', title: '点检项目' },
        {
            key: 'result',
            title: '结果',
            width: '90px',
            render: (value) => <ResultBadge status={value} />,
        },
        { key: 'checker', title: '点检人', width: '110px' },
        {
            key: 'checkTime',
            title: '点检时间',
            width: '180px',
            render: (value) => String(value ?? '').replace('T', ' ').slice(0, 19),
        },
        { key: 'remark', title: '备注' },
    ];

    const fields: FormField[] = [
        {
            key: 'equipmentId',
            label: '设备',
            type: 'select',
            required: true,
            options: equipments.map((e) => ({ label: e.name, value: e.id })),
        },
        { key: 'itemName', label: '点检项目', required: true, placeholder: '如 油位' },
        {
            key: 'result',
            label: '点检结果',
            type: 'select',
            options: [
                { label: '正常', value: 'normal' },
                { label: '异常', value: 'abnormal' },
            ],
        },
        { key: 'checker', label: '点检人' },
        { key: 'checkTime', label: '点检日期', type: 'date' },
        { key: 'remark', label: '备注', type: 'textarea' },
    ];

    return (
        <CrudPage<CheckRecord>
            entityName="点检记录"
            apiPath="/api/mes/check-records"
            permissionPrefix="mes:check"
            columns={columns}
            fields={fields}
            defaultValues={{ result: 'normal' }}
            createText="新增点检记录"
            emptyText="暂无点检记录"
        />
    );
}

// ==================== 保养计划 ====================
function MaintenancePlanTab({ equipments }: { equipments: EquipmentOption[] }) {
    const complete = async (id: number, refresh: () => void) => {
        try {
            await api.patch(`/api/mes/maintenance-plans/${id}/complete`);
            toast.success('已完成保养，下次保养日期已顺延');
            refresh();
        } catch (err: any) {
            toast.error(err.response?.data?.message || '操作失败');
        }
    };

    const columns: ColumnConfig<MaintenancePlan>[] = [
        { key: 'equipmentName', title: '设备' },
        { key: 'cycleDays', title: '保养周期(天)', width: '120px', sortable: true },
        {
            key: 'lastDate',
            title: '上次保养',
            width: '120px',
            render: (value) => (value ? String(value).slice(0, 10) : '-'),
        },
        {
            key: 'nextDate',
            title: '下次保养',
            width: '120px',
            render: (value) => (value ? String(value).slice(0, 10) : '-'),
        },
        {
            key: 'status',
            title: '状态',
            width: '100px',
            render: (value) => <PlanStatusBadge status={value} />,
        },
        { key: 'remark', title: '备注' },
    ];

    const fields: FormField[] = [
        {
            key: 'equipmentId',
            label: '设备',
            type: 'select',
            required: true,
            options: equipments.map((e) => ({ label: e.name, value: e.id })),
        },
        { key: 'cycleDays', label: '保养周期(天)', type: 'number', required: true },
        { key: 'lastDate', label: '上次保养日期', type: 'date' },
        { key: 'nextDate', label: '下次保养日期', type: 'date' },
        {
            key: 'status',
            label: '状态',
            type: 'select',
            options: [
                { label: '待保养', value: 'pending' },
                { label: '已保养', value: 'done' },
            ],
        },
        { key: 'remark', label: '备注', type: 'textarea' },
    ];

    return (
        <CrudPage<MaintenancePlan>
            entityName="保养计划"
            apiPath="/api/mes/maintenance-plans"
            permissionPrefix="mes:maintenance"
            columns={columns}
            fields={fields}
            defaultValues={{ cycleDays: 30, status: 'pending' }}
            createText="新增保养计划"
            emptyText="暂无保养计划"
            extraActions={(record, refresh) => (
                record.status !== 'done' ? (
                    <Button
                        variant="ghost"
                        size="sm"
                        className="h-8 px-2 text-primary"
                        onClick={() => complete(record.id, refresh)}
                    >
                        完成保养
                    </Button>
                ) : null
            )}
        />
    );
}

export default function EquipmentCheck() {
    const [equipments, setEquipments] = useState<EquipmentOption[]>([]);

    useEffect(() => {
        api.get('/api/mes/equipment').then((res) => setEquipments(res.data)).catch(() => { });
    }, []);

    return (
        <div className="flex flex-col h-full gap-3">
            <Tabs defaultValue="check-records" className="flex-1 min-h-0 gap-3">
                <TabsList className="shrink-0">
                    <TabsTrigger value="check-records">点检记录</TabsTrigger>
                    <TabsTrigger value="check-items">点检项目</TabsTrigger>
                    <TabsTrigger value="maintenance-plans">保养计划</TabsTrigger>
                </TabsList>
                <TabsContent value="check-records" className="min-h-0 overflow-hidden">
                    <CheckRecordTab equipments={equipments} />
                </TabsContent>
                <TabsContent value="check-items" className="min-h-0 overflow-hidden">
                    <CheckItemTab equipments={equipments} />
                </TabsContent>
                <TabsContent value="maintenance-plans" className="min-h-0 overflow-hidden">
                    <MaintenancePlanTab equipments={equipments} />
                </TabsContent>
            </Tabs>
        </div>
    );
}
