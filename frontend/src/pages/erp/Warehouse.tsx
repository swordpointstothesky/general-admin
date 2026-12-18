import { useEffect, useState } from 'react';
import api from '@/api';
import { CrudPage } from '@/components/CrudPage';
import type { ColumnConfig } from '@/components/DataTable';
import type { FormField } from '@/components/EntityFormDialog';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Badge } from '@/components/ui/badge';

interface Warehouse {
    id: number;
    code: string;
    name: string;
    address: string | null;
    remark: string | null;
    isActive: boolean;
    createTime: string;
}

interface Location {
    id: number;
    warehouseId: number;
    warehouseName: string;
    code: string;
    name: string;
    remark: string | null;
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

// ==================== 仓库 ====================
function WarehousesTab({ onMutated }: { onMutated: () => void }) {
    const columns: ColumnConfig<Warehouse>[] = [
        { key: 'code', title: '仓库编码', width: '140px', sortable: true },
        { key: 'name', title: '仓库名称', sortable: true },
        { key: 'address', title: '地址' },
        { key: 'remark', title: '备注' },
        activeColumn,
        timeColumn,
    ];

    const fields: FormField[] = [
        { key: 'code', label: '仓库编码', required: true, placeholder: '如 WH01' },
        { key: 'name', label: '仓库名称', required: true, placeholder: '请输入仓库名称' },
        { key: 'address', label: '地址' },
        { key: 'remark', label: '备注', type: 'textarea' },
        { key: 'isActive', label: '启用', type: 'switch' },
    ];

    return (
        <CrudPage<Warehouse>
            entityName="仓库"
            apiPath="/api/erp/warehouses"
            permissionPrefix="erp:warehouse"
            columns={columns}
            fields={fields}
            defaultValues={{ isActive: true }}
            createText="新增仓库"
            emptyText="暂无仓库"
            onMutated={onMutated}
        />
    );
}

// ==================== 库位 ====================
function LocationsTab({ warehouses }: { warehouses: Warehouse[] }) {
    const columns: ColumnConfig<Location>[] = [
        { key: 'warehouseName', title: '所属仓库' },
        { key: 'code', title: '库位编码', width: '140px', sortable: true },
        { key: 'name', title: '库位名称', sortable: true },
        { key: 'remark', title: '备注' },
        activeColumn,
        timeColumn,
    ];

    const fields: FormField[] = [
        {
            key: 'warehouseId',
            label: '所属仓库',
            type: 'select',
            required: true,
            options: warehouses.map((w) => ({ label: w.name, value: w.id })),
        },
        { key: 'code', label: '库位编码', required: true, placeholder: '如 A-01-01' },
        { key: 'name', label: '库位名称', required: true, placeholder: '请输入库位名称' },
        { key: 'remark', label: '备注', type: 'textarea' },
        { key: 'isActive', label: '启用', type: 'switch' },
    ];

    return (
        <CrudPage<Location>
            entityName="库位"
            apiPath="/api/erp/locations"
            permissionPrefix="erp:location"
            columns={columns}
            fields={fields}
            defaultValues={{ isActive: true }}
            createText="新增库位"
            emptyText="暂无库位"
        />
    );
}

export default function WarehousePage() {
    const [warehouses, setWarehouses] = useState<Warehouse[]>([]);

    const loadWarehouses = () => {
        api.get('/api/erp/warehouses').then((res) => setWarehouses(res.data)).catch(() => { });
    };

    useEffect(() => {
        loadWarehouses();
    }, []);

    return (
        <div className="flex flex-col h-full gap-3">
            <Tabs defaultValue="warehouses" className="flex-1 min-h-0 gap-3">
                <TabsList className="shrink-0">
                    <TabsTrigger value="warehouses">仓库</TabsTrigger>
                    <TabsTrigger value="locations">库位</TabsTrigger>
                </TabsList>
                <TabsContent value="warehouses" className="min-h-0 overflow-hidden">
                    <WarehousesTab onMutated={loadWarehouses} />
                </TabsContent>
                <TabsContent value="locations" className="min-h-0 overflow-hidden">
                    <LocationsTab warehouses={warehouses} />
                </TabsContent>
            </Tabs>
        </div>
    );
}
