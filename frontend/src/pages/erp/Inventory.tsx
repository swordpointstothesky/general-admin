import { useCallback, useEffect, useState } from 'react';
import api from '@/api';
import { CrudPage } from '@/components/CrudPage';
import type { ColumnConfig } from '@/components/DataTable';
import type { FormField } from '@/components/EntityFormDialog';
import { Badge } from '@/components/ui/badge';

interface StockRecord {
    id: number;
    materialId: number;
    materialName: string;
    warehouseName: string | null;
    locationName: string | null;
    type: string;
    quantity: number;
    beforeQty: number;
    afterQty: number;
    remark: string | null;
    createTime: string;
}

interface MaterialOption {
    id: number;
    name: string;
    stockQty: number;
}

interface WarehouseOption {
    id: number;
    name: string;
}

interface LocationOption {
    id: number;
    name: string;
    warehouseName: string;
}

export default function Inventory() {
    const [materials, setMaterials] = useState<MaterialOption[]>([]);
    const [warehouses, setWarehouses] = useState<WarehouseOption[]>([]);
    const [locations, setLocations] = useState<LocationOption[]>([]);

    const loadOptions = useCallback(() => {
        api.get('/api/erp/materials').then((res) => setMaterials(res.data)).catch(() => { });
        api.get('/api/erp/warehouses').then((res) => setWarehouses(res.data)).catch(() => { });
        api.get('/api/erp/locations').then((res) => setLocations(res.data)).catch(() => { });
    }, []);

    useEffect(() => {
        loadOptions();
    }, [loadOptions]);

    const columns: ColumnConfig<StockRecord>[] = [
        { key: 'materialName', title: '物料' },
        {
            key: 'type',
            title: '类型',
            width: '100px',
            render: (value) => (
                <Badge
                    variant={value === 'in' ? 'default' : 'secondary'}
                    className="font-normal"
                >
                    {value === 'in' ? '入库' : '出库'}
                </Badge>
            ),
        },
        { key: 'quantity', title: '数量', width: '100px', sortable: true },
        {
            key: 'warehouseName',
            title: '仓库',
            width: '120px',
            render: (value) => value || '-',
        },
        {
            key: 'locationName',
            title: '库位',
            width: '120px',
            render: (value) => value || '-',
        },
        { key: 'beforeQty', title: '操作前库存', width: '120px' },
        { key: 'afterQty', title: '操作后库存', width: '120px' },
        { key: 'remark', title: '备注' },
        {
            key: 'createTime',
            title: '操作时间',
            width: '180px',
            render: (value) => String(value ?? '').replace('T', ' ').slice(0, 19),
        },
    ];

    const fields: FormField[] = [
        {
            key: 'materialId',
            label: '物料',
            type: 'select',
            required: true,
            options: materials.map((m) => ({
                label: `${m.name}（库存 ${m.stockQty}）`,
                value: m.id,
            })),
        },
        {
            key: 'warehouseId',
            label: '仓库',
            type: 'select',
            options: warehouses.map((w) => ({ label: w.name, value: w.id })),
        },
        {
            key: 'locationId',
            label: '库位',
            type: 'select',
            options: locations.map((l) => ({ label: `${l.warehouseName} / ${l.name}`, value: l.id })),
        },
        {
            key: 'type',
            label: '类型',
            type: 'select',
            required: true,
            options: [
                { label: '入库', value: 'in' },
                { label: '出库', value: 'out' },
            ],
        },
        { key: 'quantity', label: '数量', type: 'number', required: true },
        { key: 'remark', label: '备注', type: 'textarea' },
    ];

    return (
        <CrudPage<StockRecord>
            entityName="出入库记录"
            apiPath="/api/erp/stock-records"
            permissionPrefix="erp:inventory"
            columns={columns}
            fields={fields}
            defaultValues={{ type: 'in', quantity: 1 }}
            allowEdit={false}
            createText="出入库"
            emptyText="暂无出入库记录"
            onMutated={loadOptions}
        />
    );
}
