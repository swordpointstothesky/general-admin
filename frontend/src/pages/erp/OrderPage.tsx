import { useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import { toast } from 'sonner';
import api from '@/api';
import { DataTable } from '@/components/DataTable';
import type { ColumnConfig } from '@/components/DataTable';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from '@/components/ui/dialog';
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
} from '@/components/ui/select';
import { usePermission } from '@/contexts/PermissionContext';
import { useSystem, ALL_SYSTEM_ID } from '@/contexts/SystemContext';
import { Plus, Pencil, Trash2, RefreshCw, Search, Loader2, X } from 'lucide-react';
import {
    AlertDialog,
    AlertDialogAction,
    AlertDialogCancel,
    AlertDialogContent,
    AlertDialogDescription,
    AlertDialogFooter,
    AlertDialogHeader,
    AlertDialogTitle,
} from '@/components/ui/alert-dialog';

interface Option {
    id: number;
    name: string;
    price?: number;
}

interface OrderItem {
    id?: number;
    materialId: number;
    materialName?: string;
    quantity: number;
    unitPrice: number;
    amount?: number;
}

export interface OrderRecord {
    id: number;
    orderNo: string;
    amount: number;
    orderDate: string;
    status: string;
    remark: string | null;
    items: OrderItem[];
    [key: string]: any;
}

interface StatusConf {
    label: string;
    variant: 'default' | 'secondary' | 'destructive' | 'outline';
}

interface OrderPageProps {
    entityName: string;
    apiPath: string;
    permissionPrefix: string;
    partyLabel: string;
    partyKey: string;
    partyNameKey: string;
    partyApiPath: string;
    partyStatuses: Record<string, StatusConf>;
    orderActionLabel: string;
    fulfillStatus: string;
    fulfillLabel: string;
    revokeLabel: string;
    createText: string;
    emptyText: string;
}

function StatusBadge({ status, statuses }: { status: string; statuses: Record<string, StatusConf> }) {
    const conf = statuses[status] || { label: status, variant: 'secondary' as const };
    return <Badge variant={conf.variant} className="font-normal">{conf.label}</Badge>;
}

export function OrderPage({
    entityName,
    apiPath,
    permissionPrefix,
    partyLabel,
    partyKey,
    partyNameKey,
    partyApiPath,
    partyStatuses,
    orderActionLabel,
    fulfillStatus,
    fulfillLabel,
    revokeLabel,
    createText,
    emptyText,
}: OrderPageProps) {
    const { hasPermission } = usePermission();
    const { currentSystem } = useSystem();
    const isAllSystems = currentSystem?.id === ALL_SYSTEM_ID;

    const canCreate = !isAllSystems && hasPermission(`${permissionPrefix}:create`);
    const canEdit = !isAllSystems && hasPermission(`${permissionPrefix}:edit`);
    const canDelete = !isAllSystems && hasPermission(`${permissionPrefix}:delete`);

    const [orders, setOrders] = useState<OrderRecord[]>([]);
    const [parties, setParties] = useState<Option[]>([]);
    const [materials, setMaterials] = useState<Option[]>([]);
    const [loading, setLoading] = useState(true);
    const [keyword, setKeyword] = useState('');
    const [pagination, setPagination] = useState({ page: 1, pageSize: 10, total: 0 });

    const [formOpen, setFormOpen] = useState(false);
    const [editing, setEditing] = useState<OrderRecord | null>(null);
    const [form, setForm] = useState<any>({});
    const [submitting, setSubmitting] = useState(false);

    const [deleteOpen, setDeleteOpen] = useState(false);
    const [deleting, setDeleting] = useState<OrderRecord | null>(null);
    const [removing, setRemoving] = useState(false);

    const loadOrders = async () => {
        setLoading(true);
        try {
            const res = await api.get(apiPath);
            setOrders(res.data);
        } catch {
            toast.error('加载订单失败');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadOrders();
        api.get(partyApiPath).then((res) => setParties(res.data)).catch(() => { });
        api.get('/api/erp/materials').then((res) => setMaterials(res.data)).catch(() => { });
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    const filtered = orders.filter((o) => {
        if (!keyword) return true;
        const kw = keyword.toLowerCase();
        return (
            o.orderNo.toLowerCase().includes(kw) ||
            String(o[partyNameKey] ?? '').toLowerCase().includes(kw) ||
            o.items.some((i) => (i.materialName ?? '').toLowerCase().includes(kw))
        );
    });

    const paged = filtered.slice(
        (pagination.page - 1) * pagination.pageSize,
        pagination.page * pagination.pageSize
    );

    const materialOf = (id: number) => materials.find((m) => m.id === Number(id));

    const changeStatus = async (record: OrderRecord, status: string) => {
        try {
            await api.patch(`${apiPath}/${record.id}/status`, { status });
            toast.success('状态已更新');
            loadOrders();
        } catch (err: any) {
            toast.error(err.response?.data?.message || '操作失败');
        }
    };

    const openCreate = () => {
        setEditing(null);
        setForm({
            orderNo: '',
            partyId: '',
            orderDate: new Date().toISOString().slice(0, 10),
            remark: '',
            items: [{ materialId: 0, quantity: 1, unitPrice: 0, materialName: '' }],
        });
        setFormOpen(true);
    };

    const openEdit = (record: OrderRecord) => {
        setEditing(record);
        setForm({
            orderNo: record.orderNo,
            partyId: record[partyKey],
            orderDate: String(record.orderDate ?? '').slice(0, 10),
            remark: record.remark ?? '',
            items: record.items.map((i) => ({
                materialId: i.materialId,
                materialName: i.materialName,
                quantity: i.quantity,
                unitPrice: i.unitPrice,
            })),
        });
        setFormOpen(true);
    };

    const updateItem = (index: number, patch: Partial<OrderItem>) => {
        setForm((prev: any) => {
            const items = [...prev.items];
            items[index] = { ...items[index], ...patch };
            return { ...prev, items };
        });
    };

    const addItem = () =>
        setForm((prev: any) => ({
            ...prev,
            items: [...prev.items, { materialId: 0, quantity: 1, unitPrice: 0, materialName: '' }],
        }));

    const removeItem = (index: number) =>
        setForm((prev: any) => ({
            ...prev,
            items: prev.items.filter((_: any, i: number) => i !== index),
        }));

    const formTotal = (form.items ?? []).reduce(
        (sum: number, i: OrderItem) => sum + Number(i.quantity || 0) * Number(i.unitPrice || 0),
        0
    );

    const submit = async () => {
        if (!form.partyId) {
            toast.error(`请选择${partyLabel}`);
            return;
        }
        if (!form.items?.length) {
            toast.error('至少添加一行明细');
            return;
        }
        for (let idx = 0; idx < form.items.length; idx++) {
            const item = form.items[idx];
            if (!item.materialId) {
                toast.error(`第 ${idx + 1} 行请选择物料`);
                return;
            }
            if (!(Number(item.quantity) > 0)) {
                toast.error(`第 ${idx + 1} 行数量必须大于 0`);
                return;
            }
            if (Number(item.unitPrice) < 0) {
                toast.error(`第 ${idx + 1} 行单价不能小于 0`);
                return;
            }
        }

        const payload = {
            orderNo: form.orderNo || undefined,
            [partyKey]: Number(form.partyId),
            orderDate: form.orderDate ? new Date(form.orderDate).toISOString() : undefined,
            remark: form.remark || undefined,
            items: form.items.map((i: OrderItem) => ({
                materialId: Number(i.materialId),
                quantity: Number(i.quantity),
                unitPrice: Number(i.unitPrice),
            })),
        };

        setSubmitting(true);
        try {
            if (editing) {
                await api.put(`${apiPath}/${editing.id}`, payload);
                toast.success('修改成功');
            } else {
                await api.post(apiPath, payload);
                toast.success('创建成功');
            }
            setFormOpen(false);
            loadOrders();
        } catch (err: any) {
            toast.error(err.response?.data?.message || '操作失败');
        } finally {
            setSubmitting(false);
        }
    };

    const confirmDelete = async () => {
        if (!deleting) return;
        setRemoving(true);
        try {
            await api.delete(`${apiPath}/${deleting.id}`);
            toast.success('删除成功');
            setDeleteOpen(false);
            setDeleting(null);
            loadOrders();
        } catch (err: any) {
            toast.error(err.response?.data?.message || '删除失败');
        } finally {
            setRemoving(false);
        }
    };

    const columns: ColumnConfig<OrderRecord>[] = [
        { key: 'orderNo', title: '订单号', width: '180px' },
        { key: partyNameKey, title: partyLabel },
        {
            key: 'items',
            title: '明细',
            render: (value: OrderItem[]) => {
                if (!value?.length) return '-';
                const names = value.map((i) => i.materialName || '未知物料');
                return names.length > 2
                    ? `${names.slice(0, 2).join('、')} 等 ${names.length} 项`
                    : names.join('、');
            },
        },
        {
            key: 'amount',
            title: '金额',
            width: '120px',
            render: (value) => `¥${Number(value ?? 0).toFixed(2)}`,
        },
        {
            key: 'orderDate',
            title: '下单日期',
            width: '120px',
            render: (value) => String(value ?? '').slice(0, 10),
        },
        {
            key: 'status',
            title: '状态',
            width: '100px',
            render: (value) => <StatusBadge status={value} statuses={partyStatuses} />,
        },
        { key: 'remark', title: '备注' },
    ];

    const rowActions = (record: OrderRecord): ReactNode => {
        const fulfilled = record.status === fulfillStatus;
        return (
            <>
                {record.status === 'draft' && (
                    <Button variant="ghost" size="sm" className="h-8 px-2" onClick={() => changeStatus(record, 'ordered')}>
                        {orderActionLabel}
                    </Button>
                )}
                {record.status === 'ordered' && (
                    <Button variant="ghost" size="sm" className="h-8 px-2 text-primary" onClick={() => changeStatus(record, fulfillStatus)}>
                        {fulfillLabel}
                    </Button>
                )}
                {fulfilled && (
                    <Button variant="ghost" size="sm" className="h-8 px-2" onClick={() => changeStatus(record, 'ordered')}>
                        {revokeLabel}
                    </Button>
                )}
                {(record.status === 'draft' || record.status === 'ordered') && (
                    <Button variant="ghost" size="sm" className="h-8 px-2 text-muted-foreground" onClick={() => changeStatus(record, 'cancelled')}>
                        取消
                    </Button>
                )}
                {canEdit && (
                    <Button
                        variant="ghost"
                        size="sm"
                        className="text-primary h-8 px-2"
                        disabled={fulfilled}
                        onClick={() => openEdit(record)}
                        title="编辑"
                    >
                        <Pencil className="h-3.5 w-3.5" />
                    </Button>
                )}
                {canDelete && (
                    <Button
                        variant="ghost"
                        size="sm"
                        className="text-destructive h-8 px-2"
                        disabled={fulfilled}
                        onClick={() => {
                            setDeleting(record);
                            setDeleteOpen(true);
                        }}
                        title="删除"
                    >
                        <Trash2 className="h-3.5 w-3.5" />
                    </Button>
                )}
            </>
        );
    };

    return (
        <div className="flex flex-col h-full gap-3">
            <div className="rounded-lg bg-background p-4 shrink-0">
                <div className="flex items-center gap-3">
                    <div className="relative w-64">
                        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
                        <Input
                            placeholder="搜索订单号 / 往来单位 / 物料..."
                            value={keyword}
                            onChange={(e) => {
                                setKeyword(e.target.value);
                                setPagination((p) => ({ ...p, page: 1 }));
                            }}
                            className="h-10 pl-9"
                        />
                    </div>
                    <Button className="h-10" onClick={loadOrders}>查询</Button>
                    <Button
                        variant="outline"
                        className="h-10"
                        onClick={() => {
                            setKeyword('');
                            setPagination((p) => ({ ...p, page: 1 }));
                        }}
                    >
                        重置
                    </Button>
                    {isAllSystems && (
                        <span className="ml-auto text-sm text-muted-foreground">
                            当前为「全部系统」汇总视图，切换到具体系统后可编辑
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
                    pagination={{
                        page: pagination.page,
                        pageSize: pagination.pageSize,
                        total: filtered.length,
                        onPageChange: (page, pageSize) => setPagination({ page, pageSize, total: filtered.length }),
                    }}
                    emptyText={emptyText}
                    toolbar={
                        <>
                            {canCreate && (
                                <Button size="sm" onClick={openCreate}>
                                    <Plus className="mr-1.5 h-4 w-4" />
                                    {createText}
                                </Button>
                            )}
                        </>
                    }
                    toolbarRight={
                        <Button size="icon" variant="ghost" className="h-8 w-8" onClick={loadOrders} title="刷新">
                            <RefreshCw className="h-4 w-4" />
                        </Button>
                    }
                    actions={isAllSystems ? undefined : rowActions}
                    actionsWidth="260px"
                />
            </div>

            <Dialog open={formOpen} onOpenChange={setFormOpen}>
                <DialogContent className="w-[95vw] sm:max-w-[860px] p-0 flex flex-col max-h-[90vh]">
                    <DialogHeader className="px-6 pt-6 pb-4 border-b">
                        <DialogTitle>{editing ? `编辑${entityName}` : `新增${entityName}`}</DialogTitle>
                        <DialogDescription>
                            {editing ? `修改${entityName}信息与明细` : `填写${entityName}信息并添加明细`}
                        </DialogDescription>
                    </DialogHeader>

                    <div className="flex-1 overflow-y-auto px-6 py-4 space-y-4">
                        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
                            <div className="space-y-1.5">
                                <Label className="text-sm">订单号</Label>
                                <Input
                                    value={form.orderNo ?? ''}
                                    onChange={(e) => setForm({ ...form, orderNo: e.target.value })}
                                    placeholder="留空自动生成"
                                />
                            </div>
                            <div className="space-y-1.5">
                                <Label className="text-sm">
                                    {partyLabel}
                                    <span className="text-destructive ml-1">*</span>
                                </Label>
                                <Select
                                    value={form.partyId ? String(form.partyId) : ''}
                                    onValueChange={(v) => setForm({ ...form, partyId: Number(v) })}
                                >
                                    <SelectTrigger className="w-full">
                                        <span className={form.partyId ? 'flex-1 text-left truncate' : 'flex-1 text-left truncate text-muted-foreground'}>
                                            {parties.find((p) => String(p.id) === String(form.partyId))?.name || `请选择${partyLabel}`}
                                        </span>
                                    </SelectTrigger>
                                    <SelectContent>
                                        {parties.map((p) => (
                                            <SelectItem key={p.id} value={String(p.id)}>{p.name}</SelectItem>
                                        ))}
                                    </SelectContent>
                                </Select>
                            </div>
                            <div className="space-y-1.5">
                                <Label className="text-sm">下单日期</Label>
                                <Input
                                    type="date"
                                    value={form.orderDate ?? ''}
                                    onChange={(e) => setForm({ ...form, orderDate: e.target.value })}
                                />
                            </div>
                        </div>

                        <div className="space-y-2">
                            <div className="flex items-center justify-between">
                                <Label className="text-sm">订单明细</Label>
                                <Button type="button" size="sm" variant="outline" onClick={addItem}>
                                    <Plus className="mr-1 h-3.5 w-3.5" />
                                    添加明细
                                </Button>
                            </div>

                            <div className="border rounded-lg overflow-hidden">
                                <table className="w-full text-sm">
                                    <thead className="bg-muted/50">
                                        <tr>
                                            <th className="text-left px-3 py-2 font-medium">物料</th>
                                            <th className="text-left px-3 py-2 font-medium w-28">数量</th>
                                            <th className="text-left px-3 py-2 font-medium w-32">单价</th>
                                            <th className="text-right px-3 py-2 font-medium w-28">金额</th>
                                            <th className="w-12" />
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {(form.items ?? []).map((item: OrderItem, index: number) => {
                                            const amount = Number(item.quantity || 0) * Number(item.unitPrice || 0);
                                            return (
                                                <tr key={index} className="border-t">
                                                    <td className="px-3 py-2">
                                                        <Select
                                                            value={item.materialId ? String(item.materialId) : ''}
                                                            onValueChange={(v) => {
                                                                const material = materialOf(Number(v));
                                                                updateItem(index, {
                                                                    materialId: Number(v),
                                                                    materialName: material?.name,
                                                                    unitPrice: item.unitPrice || material?.price || 0,
                                                                });
                                                            }}
                                                        >
                                                            <SelectTrigger className="h-9 w-full">
                                                                <span className={item.materialId ? 'flex-1 text-left truncate' : 'flex-1 text-left truncate text-muted-foreground'}>
                                                                    {materialOf(item.materialId)?.name || item.materialName || '选择物料'}
                                                                </span>
                                                            </SelectTrigger>
                                                            <SelectContent>
                                                                {materials.map((m) => (
                                                                    <SelectItem key={m.id} value={String(m.id)}>{m.name}</SelectItem>
                                                                ))}
                                                            </SelectContent>
                                                        </Select>
                                                    </td>
                                                    <td className="px-3 py-2">
                                                        <Input
                                                            type="number"
                                                            min={0}
                                                            value={item.quantity}
                                                            onChange={(e) => updateItem(index, { quantity: Number(e.target.value) })}
                                                        />
                                                    </td>
                                                    <td className="px-3 py-2">
                                                        <Input
                                                            type="number"
                                                            min={0}
                                                            step="0.01"
                                                            value={item.unitPrice}
                                                            onChange={(e) => updateItem(index, { unitPrice: Number(e.target.value) })}
                                                        />
                                                    </td>
                                                    <td className="px-3 py-2 text-right text-muted-foreground">
                                                        ¥{amount.toFixed(2)}
                                                    </td>
                                                    <td className="px-3 py-2 text-center">
                                                        <Button
                                                            type="button"
                                                            size="icon"
                                                            variant="ghost"
                                                            className="h-8 w-8 text-muted-foreground"
                                                            disabled={form.items.length <= 1}
                                                            onClick={() => removeItem(index)}
                                                        >
                                                            <X className="h-4 w-4" />
                                                        </Button>
                                                    </td>
                                                </tr>
                                            );
                                        })}
                                    </tbody>
                                </table>
                            </div>
                            <div className="flex justify-end text-sm">
                                <span className="text-muted-foreground mr-2">合计金额</span>
                                <span className="font-semibold">¥{formTotal.toFixed(2)}</span>
                            </div>
                        </div>

                        <div className="space-y-1.5">
                            <Label className="text-sm">备注</Label>
                            <textarea
                                value={form.remark ?? ''}
                                onChange={(e) => setForm({ ...form, remark: e.target.value })}
                                rows={3}
                                className="w-full px-3 py-2 border rounded-md text-sm bg-background focus:outline-none focus:ring-2 focus:ring-ring resize-none"
                            />
                        </div>
                    </div>

                    <DialogFooter className="px-6 pb-6 pt-4 border-t">
                        <Button variant="outline" onClick={() => setFormOpen(false)}>取消</Button>
                        <Button onClick={submit} disabled={submitting}>
                            {submitting && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
                            {editing ? '保存修改' : '创建'}
                        </Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>

            <AlertDialog open={deleteOpen} onOpenChange={setDeleteOpen}>
                <AlertDialogContent>
                    <AlertDialogHeader>
                        <AlertDialogTitle>确认删除</AlertDialogTitle>
                        <AlertDialogDescription>
                            确定要删除这条{entityName}记录吗？此操作不可撤销。
                        </AlertDialogDescription>
                    </AlertDialogHeader>
                    <AlertDialogFooter>
                        <AlertDialogCancel>取消</AlertDialogCancel>
                        <AlertDialogAction
                            onClick={confirmDelete}
                            disabled={removing}
                            className="bg-destructive hover:bg-destructive/90"
                        >
                            {removing && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
                            确认删除
                        </AlertDialogAction>
                    </AlertDialogFooter>
                </AlertDialogContent>
            </AlertDialog>
        </div>
    );
}
