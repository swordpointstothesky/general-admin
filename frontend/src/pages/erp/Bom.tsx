import { useEffect, useState } from 'react';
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

interface Material {
    id: number;
    name: string;
    unit: string;
    price: number;
}

interface BomItem {
    materialId: number;
    materialName?: string;
    quantity: number;
    unit: string;
}

interface Bom {
    id: number;
    code: string;
    name: string;
    productMaterialId: number;
    productName: string;
    version: string;
    remark: string | null;
    isActive: boolean;
    createTime: string;
    items: BomItem[];
}

export default function BomPage() {
    const { hasPermission } = usePermission();
    const { currentSystem } = useSystem();
    const isAllSystems = currentSystem?.id === ALL_SYSTEM_ID;

    const canCreate = !isAllSystems && hasPermission('erp:bom:create');
    const canEdit = !isAllSystems && hasPermission('erp:bom:edit');
    const canDelete = !isAllSystems && hasPermission('erp:bom:delete');

    const [boms, setBoms] = useState<Bom[]>([]);
    const [materials, setMaterials] = useState<Material[]>([]);
    const [loading, setLoading] = useState(true);
    const [keyword, setKeyword] = useState('');
    const [pagination, setPagination] = useState({ page: 1, pageSize: 10, total: 0 });

    const [formOpen, setFormOpen] = useState(false);
    const [editing, setEditing] = useState<Bom | null>(null);
    const [form, setForm] = useState<any>({});
    const [submitting, setSubmitting] = useState(false);

    const [deleteOpen, setDeleteOpen] = useState(false);
    const [deleting, setDeleting] = useState<Bom | null>(null);
    const [removing, setRemoving] = useState(false);

    const loadBoms = async () => {
        setLoading(true);
        try {
            const res = await api.get('/api/erp/boms');
            setBoms(res.data);
        } catch {
            toast.error('加载 BOM 失败');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadBoms();
        api.get('/api/erp/materials').then((res) => setMaterials(res.data)).catch(() => { });
    }, []);

    const materialOf = (id: number) => materials.find((m) => m.id === Number(id));

    const filtered = boms.filter((b) => {
        if (!keyword) return true;
        const kw = keyword.toLowerCase();
        return (
            b.code.toLowerCase().includes(kw) ||
            b.name.toLowerCase().includes(kw) ||
            (b.productName ?? '').toLowerCase().includes(kw)
        );
    });

    const paged = filtered.slice(
        (pagination.page - 1) * pagination.pageSize,
        pagination.page * pagination.pageSize
    );

    const openCreate = () => {
        setEditing(null);
        setForm({
            code: '',
            name: '',
            productMaterialId: '',
            version: 'V1.0',
            remark: '',
            isActive: true,
            items: [{ materialId: 0, quantity: 1, unit: '' }],
        });
        setFormOpen(true);
    };

    const openEdit = (bom: Bom) => {
        setEditing(bom);
        setForm({
            code: bom.code,
            name: bom.name,
            productMaterialId: bom.productMaterialId,
            version: bom.version,
            remark: bom.remark ?? '',
            isActive: bom.isActive,
            items: bom.items.map((i) => ({
                materialId: i.materialId,
                materialName: i.materialName,
                quantity: i.quantity,
                unit: i.unit,
            })),
        });
        setFormOpen(true);
    };

    const updateItem = (index: number, patch: Partial<BomItem>) => {
        setForm((prev: any) => {
            const items = [...prev.items];
            items[index] = { ...items[index], ...patch };
            return { ...prev, items };
        });
    };

    const submit = async () => {
        if (!form.code?.trim()) { toast.error('请填写 BOM 编码'); return; }
        if (!form.name?.trim()) { toast.error('请填写 BOM 名称'); return; }
        if (!form.productMaterialId) { toast.error('请选择产出物料'); return; }
        if (!form.items?.length) { toast.error('至少添加一行组成物料'); return; }
        for (let idx = 0; idx < form.items.length; idx++) {
            const item = form.items[idx];
            if (!item.materialId) { toast.error(`第 ${idx + 1} 行请选择物料`); return; }
            if (!(Number(item.quantity) > 0)) { toast.error(`第 ${idx + 1} 行用量必须大于 0`); return; }
        }

        const payload = {
            code: form.code.trim(),
            name: form.name.trim(),
            productMaterialId: Number(form.productMaterialId),
            version: form.version || 'V1.0',
            remark: form.remark || undefined,
            isActive: !!form.isActive,
            items: form.items.map((i: BomItem) => ({
                materialId: Number(i.materialId),
                quantity: Number(i.quantity),
                unit: i.unit || undefined,
            })),
        };

        setSubmitting(true);
        try {
            if (editing) {
                await api.put(`/api/erp/boms/${editing.id}`, payload);
                toast.success('修改成功');
            } else {
                await api.post('/api/erp/boms', payload);
                toast.success('创建成功');
            }
            setFormOpen(false);
            loadBoms();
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
            await api.delete(`/api/erp/boms/${deleting.id}`);
            toast.success('删除成功');
            setDeleteOpen(false);
            setDeleting(null);
            loadBoms();
        } catch (err: any) {
            toast.error(err.response?.data?.message || '删除失败');
        } finally {
            setRemoving(false);
        }
    };

    const columns: ColumnConfig<Bom>[] = [
        { key: 'code', title: 'BOM 编码', width: '140px', sortable: true },
        { key: 'name', title: 'BOM 名称' },
        { key: 'productName', title: '产出物料' },
        { key: 'version', title: '版本', width: '90px' },
        {
            key: 'items',
            title: '组成物料',
            render: (value: BomItem[]) => {
                if (!value?.length) return '-';
                const names = value.map((i) => i.materialName || '未知物料');
                return names.length > 2 ? `${names.slice(0, 2).join('、')} 等 ${names.length} 项` : names.join('、');
            },
        },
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
        { key: 'remark', title: '备注' },
    ];

    return (
        <div className="flex flex-col h-full gap-3">
            <div className="rounded-lg bg-background p-4 shrink-0">
                <div className="flex items-center gap-3">
                    <div className="relative w-64">
                        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
                        <Input
                            placeholder="搜索编码 / 名称 / 产出物料..."
                            value={keyword}
                            onChange={(e) => {
                                setKeyword(e.target.value);
                                setPagination((p) => ({ ...p, page: 1 }));
                            }}
                            className="h-10 pl-9"
                        />
                    </div>
                    <Button className="h-10" onClick={loadBoms}>查询</Button>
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
                    emptyText="暂无 BOM"
                    toolbar={
                        <>
                            {canCreate && (
                                <Button size="sm" onClick={openCreate}>
                                    <Plus className="mr-1.5 h-4 w-4" />
                                    新增 BOM
                                </Button>
                            )}
                        </>
                    }
                    toolbarRight={
                        <Button size="icon" variant="ghost" className="h-8 w-8" onClick={loadBoms} title="刷新">
                            <RefreshCw className="h-4 w-4" />
                        </Button>
                    }
                    actions={isAllSystems ? undefined : (record) => (
                        <>
                            {canEdit && (
                                <Button variant="ghost" size="sm" className="text-primary h-8 px-2" onClick={() => openEdit(record)} title="编辑">
                                    <Pencil className="h-3.5 w-3.5" />
                                </Button>
                            )}
                            {canDelete && (
                                <Button
                                    variant="ghost"
                                    size="sm"
                                    className="text-destructive h-8 px-2"
                                    onClick={() => { setDeleting(record); setDeleteOpen(true); }}
                                    title="删除"
                                >
                                    <Trash2 className="h-3.5 w-3.5" />
                                </Button>
                            )}
                        </>
                    )}
                    actionsWidth="100px"
                />
            </div>

            <Dialog open={formOpen} onOpenChange={setFormOpen}>
                <DialogContent className="w-[95vw] sm:max-w-[820px] p-0 flex flex-col max-h-[90vh]">
                    <DialogHeader className="px-6 pt-6 pb-4 border-b">
                        <DialogTitle>{editing ? '编辑 BOM' : '新增 BOM'}</DialogTitle>
                        <DialogDescription>维护 BOM 基本信息与组成物料清单</DialogDescription>
                    </DialogHeader>

                    <div className="flex-1 overflow-y-auto px-6 py-4 space-y-4">
                        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
                            <div className="space-y-1.5">
                                <Label className="text-sm">BOM 编码<span className="text-destructive ml-1">*</span></Label>
                                <Input value={form.code ?? ''} onChange={(e) => setForm({ ...form, code: e.target.value })} placeholder="如 BOM001" />
                            </div>
                            <div className="space-y-1.5">
                                <Label className="text-sm">BOM 名称<span className="text-destructive ml-1">*</span></Label>
                                <Input value={form.name ?? ''} onChange={(e) => setForm({ ...form, name: e.target.value })} placeholder="请输入名称" />
                            </div>
                            <div className="space-y-1.5">
                                <Label className="text-sm">版本</Label>
                                <Input value={form.version ?? ''} onChange={(e) => setForm({ ...form, version: e.target.value })} />
                            </div>
                        </div>

                        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                            <div className="space-y-1.5">
                                <Label className="text-sm">产出物料<span className="text-destructive ml-1">*</span></Label>
                                <Select
                                    value={form.productMaterialId ? String(form.productMaterialId) : ''}
                                    onValueChange={(v) => setForm({ ...form, productMaterialId: Number(v) })}
                                >
                                    <SelectTrigger className="w-full">
                                        <span className={form.productMaterialId ? 'flex-1 text-left truncate' : 'flex-1 text-left truncate text-muted-foreground'}>
                                            {materialOf(form.productMaterialId)?.name || '请选择产出物料'}
                                        </span>
                                    </SelectTrigger>
                                    <SelectContent>
                                        {materials.map((m) => (
                                            <SelectItem key={m.id} value={String(m.id)}>{m.name}</SelectItem>
                                        ))}
                                    </SelectContent>
                                </Select>
                            </div>
                            <div className="space-y-1.5">
                                <Label className="text-sm">启用状态</Label>
                                <Select
                                    value={form.isActive ? 'true' : 'false'}
                                    onValueChange={(v) => setForm({ ...form, isActive: v === 'true' })}
                                >
                                    <SelectTrigger className="w-full">
                                        <span className="flex-1 text-left">{form.isActive ? '启用' : '停用'}</span>
                                    </SelectTrigger>
                                    <SelectContent>
                                        <SelectItem value="true">启用</SelectItem>
                                        <SelectItem value="false">停用</SelectItem>
                                    </SelectContent>
                                </Select>
                            </div>
                        </div>

                        <div className="space-y-2">
                            <div className="flex items-center justify-between">
                                <Label className="text-sm">组成物料</Label>
                                <Button
                                    type="button"
                                    size="sm"
                                    variant="outline"
                                    onClick={() => setForm((prev: any) => ({
                                        ...prev,
                                        items: [...prev.items, { materialId: 0, quantity: 1, unit: '' }],
                                    }))}
                                >
                                    <Plus className="mr-1 h-3.5 w-3.5" />
                                    添加物料
                                </Button>
                            </div>
                            <div className="border rounded-lg overflow-hidden">
                                <table className="w-full text-sm">
                                    <thead className="bg-muted/50">
                                        <tr>
                                            <th className="text-left px-3 py-2 font-medium">物料</th>
                                            <th className="text-left px-3 py-2 font-medium w-28">用量</th>
                                            <th className="text-left px-3 py-2 font-medium w-28">单位</th>
                                            <th className="w-12" />
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {(form.items ?? []).map((item: BomItem, index: number) => (
                                            <tr key={index} className="border-t">
                                                <td className="px-3 py-2">
                                                    <Select
                                                        value={item.materialId ? String(item.materialId) : ''}
                                                        onValueChange={(v) => {
                                                            const material = materialOf(Number(v));
                                                            updateItem(index, {
                                                                materialId: Number(v),
                                                                materialName: material?.name,
                                                                unit: item.unit || material?.unit || '',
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
                                                        step="0.01"
                                                        value={item.quantity}
                                                        onChange={(e) => updateItem(index, { quantity: Number(e.target.value) })}
                                                    />
                                                </td>
                                                <td className="px-3 py-2">
                                                    <Input
                                                        value={item.unit}
                                                        onChange={(e) => updateItem(index, { unit: e.target.value })}
                                                        placeholder="如 件"
                                                    />
                                                </td>
                                                <td className="px-3 py-2 text-center">
                                                    <Button
                                                        type="button"
                                                        size="icon"
                                                        variant="ghost"
                                                        className="h-8 w-8 text-muted-foreground"
                                                        disabled={form.items.length <= 1}
                                                        onClick={() => setForm((prev: any) => ({
                                                            ...prev,
                                                            items: prev.items.filter((_: any, i: number) => i !== index),
                                                        }))}
                                                    >
                                                        <X className="h-4 w-4" />
                                                    </Button>
                                                </td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </table>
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
                        <AlertDialogDescription>确定要删除该 BOM 吗？其组成物料明细将一并删除。</AlertDialogDescription>
                    </AlertDialogHeader>
                    <AlertDialogFooter>
                        <AlertDialogCancel>取消</AlertDialogCancel>
                        <AlertDialogAction onClick={confirmDelete} disabled={removing} className="bg-destructive hover:bg-destructive/90">
                            {removing && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
                            确认删除
                        </AlertDialogAction>
                    </AlertDialogFooter>
                </AlertDialogContent>
            </AlertDialog>
        </div>
    );
}
