import { CrudPage } from '@/components/CrudPage';
import type { ColumnConfig } from '@/components/DataTable';
import type { FormField } from '@/components/EntityFormDialog';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Badge } from '@/components/ui/badge';

interface Customer {
    id: number;
    code: string;
    name: string;
    contact: string | null;
    phone: string | null;
    address: string | null;
    remark: string | null;
    isActive: boolean;
    createTime: string;
}

interface Supplier extends Customer { }

interface Material {
    id: number;
    code: string;
    name: string;
    spec: string | null;
    unit: string;
    category: string;
    price: number;
    stockQty: number;
    isActive: boolean;
    createTime: string;
}

const activeColumn: ColumnConfig<any> = {
    key: 'isActive',
    title: '启用',
    width: '80px',
    render: (value) => (
        <Badge variant={value ? 'default' : 'secondary'} className="font-normal">
            {value ? '启用' : '停用'}
        </Badge>
    ),
};

const timeColumn: ColumnConfig<any> = {
    key: 'createTime',
    title: '创建时间',
    width: '160px',
    render: (value) => String(value ?? '').slice(0, 10),
};

// ==================== 客户 ====================
function CustomersTab() {
    const columns: ColumnConfig<Customer>[] = [
        { key: 'code', title: '客户编码', width: '140px', sortable: true },
        { key: 'name', title: '客户名称', sortable: true },
        { key: 'contact', title: '联系人' },
        { key: 'phone', title: '联系电话' },
        { key: 'address', title: '地址' },
        { key: 'remark', title: '备注' },
        activeColumn,
        timeColumn,
    ];

    const fields: FormField[] = [
        { key: 'code', label: '客户编码', required: true, placeholder: '如 C001' },
        { key: 'name', label: '客户名称', required: true, placeholder: '请输入客户名称' },
        { key: 'contact', label: '联系人' },
        { key: 'phone', label: '联系电话' },
        { key: 'address', label: '地址' },
        { key: 'remark', label: '备注', type: 'textarea' },
        { key: 'isActive', label: '启用', type: 'switch' },
    ];

    return (
        <CrudPage<Customer>
            entityName="客户"
            apiPath="/api/erp/customers"
            permissionPrefix="erp:customer"
            columns={columns}
            fields={fields}
            defaultValues={{ isActive: true }}
            createText="新增客户"
        />
    );
}

// ==================== 供应商 ====================
function SuppliersTab() {
    const columns: ColumnConfig<Supplier>[] = [
        { key: 'code', title: '供应商编码', width: '140px', sortable: true },
        { key: 'name', title: '供应商名称', sortable: true },
        { key: 'contact', title: '联系人' },
        { key: 'phone', title: '联系电话' },
        { key: 'address', title: '地址' },
        { key: 'remark', title: '备注' },
        activeColumn,
        timeColumn,
    ];

    const fields: FormField[] = [
        { key: 'code', label: '供应商编码', required: true, placeholder: '如 S001' },
        { key: 'name', label: '供应商名称', required: true, placeholder: '请输入供应商名称' },
        { key: 'contact', label: '联系人' },
        { key: 'phone', label: '联系电话' },
        { key: 'address', label: '地址' },
        { key: 'remark', label: '备注', type: 'textarea' },
        { key: 'isActive', label: '启用', type: 'switch' },
    ];

    return (
        <CrudPage<Supplier>
            entityName="供应商"
            apiPath="/api/erp/suppliers"
            permissionPrefix="erp:supplier"
            columns={columns}
            fields={fields}
            defaultValues={{ isActive: true }}
            createText="新增供应商"
        />
    );
}

// ==================== 物料 ====================
function MaterialsTab() {
    const columns: ColumnConfig<Material>[] = [
        { key: 'code', title: '物料编码', width: '140px', sortable: true },
        { key: 'name', title: '物料名称', sortable: true },
        { key: 'spec', title: '规格型号' },
        { key: 'unit', title: '单位', width: '80px' },
        {
            key: 'category',
            title: '类别',
            width: '100px',
            render: (value) => (
                <Badge variant="outline" className="font-normal">
                    {value || '-'}
                </Badge>
            ),
        },
        {
            key: 'price',
            title: '单价',
            width: '100px',
            render: (value) => `¥${Number(value ?? 0).toFixed(2)}`,
        },
        {
            key: 'stockQty',
            title: '当前库存',
            width: '110px',
            sortable: true,
            render: (value) => Number(value ?? 0),
        },
        activeColumn,
        timeColumn,
    ];

    const fields: FormField[] = [
        { key: 'code', label: '物料编码', required: true, placeholder: '如 M001' },
        { key: 'name', label: '物料名称', required: true, placeholder: '请输入物料名称' },
        { key: 'spec', label: '规格型号' },
        { key: 'unit', label: '计量单位', required: true, placeholder: '如 件 / 个 / kg' },
        {
            key: 'category',
            label: '类别',
            type: 'select',
            required: true,
            options: [
                { label: '原材料', value: '原材料' },
                { label: '成品', value: '成品' },
            ],
        },
        { key: 'price', label: '单价', type: 'number' },
        { key: 'stockQty', label: '当前库存', type: 'number' },
        { key: 'isActive', label: '启用', type: 'switch' },
    ];

    return (
        <CrudPage<Material>
            entityName="物料"
            apiPath="/api/erp/materials"
            permissionPrefix="erp:material"
            columns={columns}
            fields={fields}
            defaultValues={{ category: '原材料', unit: '件', price: 0, stockQty: 0, isActive: true }}
            createText="新增物料"
        />
    );
}

export default function MasterData() {
    return (
        <div className="flex flex-col h-full gap-3">
            <Tabs defaultValue="customers" className="flex-1 min-h-0 gap-3">
                <TabsList className="shrink-0">
                    <TabsTrigger value="customers">客户</TabsTrigger>
                    <TabsTrigger value="suppliers">供应商</TabsTrigger>
                    <TabsTrigger value="materials">物料</TabsTrigger>
                </TabsList>
                <TabsContent value="customers" className="min-h-0 overflow-hidden">
                    <CustomersTab />
                </TabsContent>
                <TabsContent value="suppliers" className="min-h-0 overflow-hidden">
                    <SuppliersTab />
                </TabsContent>
                <TabsContent value="materials" className="min-h-0 overflow-hidden">
                    <MaterialsTab />
                </TabsContent>
            </Tabs>
        </div>
    );
}
