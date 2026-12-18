import { useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import { toast } from 'sonner';
import api from '@/api';
import { DataTable } from '@/components/DataTable';
import type { ColumnConfig } from '@/components/DataTable';
import { EntityFormDialog } from '@/components/EntityFormDialog';
import type { FormField } from '@/components/EntityFormDialog';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { usePermission } from '@/contexts/PermissionContext';
import { useSystem, ALL_SYSTEM_ID } from '@/contexts/SystemContext';
import { Plus, Pencil, Trash2, RefreshCw, Search, Loader2 } from 'lucide-react';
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

export interface CrudPageProps<T extends Record<string, any>> {
    /** 实体名称，用于弹窗标题 */
    entityName: string;
    /** 接口基础路径，如 /api/erp/customers */
    apiPath: string;
    columns: ColumnConfig<T>[];
    fields: FormField[];
    /** 权限前缀，如 erp:customer；不传则不校验权限 */
    permissionPrefix?: string;
    /** 新增时的默认表单值 */
    defaultValues?: Record<string, any>;
    /** 是否允许编辑（默认 true） */
    allowEdit?: boolean;
    /** 是否允许删除（默认 true） */
    allowDelete?: boolean;
    editDisabled?: (record: T) => boolean;
    deleteDisabled?: (record: T) => boolean;
    /** 额外操作按钮（可调用 refresh 刷新列表） */
    extraActions?: (record: T, refresh: () => void) => ReactNode;
    /** 工具栏额外按钮 */
    toolbarExtra?: (refresh: () => void) => ReactNode;
    createText?: string;
    emptyText?: string;
    /** 新增/编辑/删除成功后回调 */
    onMutated?: () => void;
}

export function CrudPage<T extends Record<string, any>>({
    entityName,
    apiPath,
    columns,
    fields,
    permissionPrefix,
    defaultValues = {},
    allowEdit = true,
    allowDelete = true,
    editDisabled,
    deleteDisabled,
    extraActions,
    toolbarExtra,
    createText,
    emptyText,
    onMutated,
}: CrudPageProps<T>) {
    const { hasPermission } = usePermission();
    const { currentSystem } = useSystem();
    // 「全部系统」为跨系统汇总视图，数据可能来自多个系统，禁止在此模式下写入
    const isAllSystems = currentSystem?.id === ALL_SYSTEM_ID;

    const canCreate = !isAllSystems && (!permissionPrefix || hasPermission(`${permissionPrefix}:create`));
    const canEdit = allowEdit && !isAllSystems && (!permissionPrefix || hasPermission(`${permissionPrefix}:edit`));
    const canDelete = allowDelete && !isAllSystems && (!permissionPrefix || hasPermission(`${permissionPrefix}:delete`));

    const [items, setItems] = useState<T[]>([]);
    const [loading, setLoading] = useState(true);
    const [keyword, setKeyword] = useState('');
    const [pagination, setPagination] = useState({ page: 1, pageSize: 10, total: 0 });
    const [sortField, setSortField] = useState('id');
    const [sortOrder, setSortOrder] = useState<'asc' | 'desc'>('desc');

    const [formOpen, setFormOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<T | null>(null);
    const [formData, setFormData] = useState<Record<string, any>>({});
    const [submitting, setSubmitting] = useState(false);

    const [deleteOpen, setDeleteOpen] = useState(false);
    const [deletingItem, setDeletingItem] = useState<T | null>(null);
    const [deleting, setDeleting] = useState(false);

    const fetchItems = async () => {
        setLoading(true);
        try {
            const res = await api.get(apiPath);
            setItems(res.data);
        } catch {
            toast.error('加载数据失败');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchItems();
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    // ========== 搜索 + 排序 + 分页 ==========
    const filteredData = items.filter((item) => {
        if (!keyword) return true;
        const kw = keyword.toLowerCase();
        return Object.values(item).some((v) => String(v ?? '').toLowerCase().includes(kw));
    });

    const sortedData = [...filteredData].sort((a: any, b: any) => {
        const av = a[sortField];
        const bv = b[sortField];
        if (av < bv) return sortOrder === 'asc' ? -1 : 1;
        if (av > bv) return sortOrder === 'asc' ? 1 : -1;
        return 0;
    });

    const pagedData = sortedData.slice(
        (pagination.page - 1) * pagination.pageSize,
        pagination.page * pagination.pageSize
    );

    const tablePagination = {
        page: pagination.page,
        pageSize: pagination.pageSize,
        total: filteredData.length,
        onPageChange: (page: number, pageSize: number) =>
            setPagination({ page, pageSize, total: filteredData.length }),
    };

    // ========== 新增 / 编辑 / 删除 ==========
    const handleOpenCreate = () => {
        setEditingItem(null);
        setFormData({ ...defaultValues });
        setFormOpen(true);
    };

    const handleOpenEdit = (item: T) => {
        setEditingItem(item);
        setFormData({ ...item });
        setFormOpen(true);
    };

    const handleSubmit = async () => {
        setSubmitting(true);
        try {
            if (editingItem) {
                await api.put(`${apiPath}/${editingItem.id}`, formData);
                toast.success('修改成功');
            } else {
                await api.post(apiPath, formData);
                toast.success('创建成功');
            }
            setFormOpen(false);
            fetchItems();
            onMutated?.();
        } catch (err: any) {
            toast.error(err.response?.data?.message || '操作失败');
        } finally {
            setSubmitting(false);
        }
    };

    const handleConfirmDelete = async () => {
        if (!deletingItem) return;
        setDeleting(true);
        try {
            await api.delete(`${apiPath}/${deletingItem.id}`);
            toast.success('删除成功');
            setDeleteOpen(false);
            setDeletingItem(null);
            fetchItems();
            onMutated?.();
        } catch (err: any) {
            toast.error(err.response?.data?.message || '删除失败');
        } finally {
            setDeleting(false);
        }
    };

    return (
        <div className="flex flex-col h-full gap-3">
            {/* 查询栏 */}
            <div className="rounded-lg bg-background p-4 shrink-0">
                <div className="flex items-center gap-3">
                    <div className="relative w-64">
                        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
                        <Input
                            placeholder="搜索所有字段..."
                            value={keyword}
                            onChange={(e) => {
                                setKeyword(e.target.value);
                                setPagination((p) => ({ ...p, page: 1 }));
                            }}
                            className="h-10 pl-9"
                        />
                    </div>
                    <Button className="h-10" onClick={fetchItems}>查询</Button>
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

            {/* 表格 */}
            <div className="flex-1 overflow-hidden mb-4">
                <DataTable
                    columns={columns}
                    data={pagedData}
                    loading={loading}
                    rowKey="id"
                    showIndex
                    indexOffset={(pagination.page - 1) * pagination.pageSize}
                    sortField={sortField}
                    sortOrder={sortOrder}
                    onSortChange={(field, order) => {
                        setSortField(field);
                        setSortOrder(order);
                    }}
                    pagination={tablePagination}
                    emptyText={emptyText || '暂无数据'}
                    toolbar={
                        <>
                            {canCreate && (
                                <Button size="sm" onClick={handleOpenCreate}>
                                    <Plus className="mr-1.5 h-4 w-4" />
                                    {createText || '新增'}
                                </Button>
                            )}
                            {toolbarExtra?.(fetchItems)}
                        </>
                    }
                    toolbarRight={
                        <Button size="icon" variant="ghost" className="h-8 w-8" onClick={fetchItems} title="刷新">
                            <RefreshCw className="h-4 w-4" />
                        </Button>
                    }
                    actions={isAllSystems ? undefined : (record) => (
                        <>
                            {extraActions?.(record, fetchItems)}
                            {canEdit && (
                                <Button
                                    variant="ghost"
                                    size="sm"
                                    className="text-primary h-8 px-2"
                                    disabled={editDisabled?.(record)}
                                    onClick={() => handleOpenEdit(record)}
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
                                    disabled={deleteDisabled?.(record)}
                                    onClick={() => {
                                        setDeletingItem(record);
                                        setDeleteOpen(true);
                                    }}
                                    title="删除"
                                >
                                    <Trash2 className="h-3.5 w-3.5" />
                                </Button>
                            )}
                        </>
                    )}
                />
            </div>

            {/* 新增/编辑弹窗 */}
            <EntityFormDialog
                open={formOpen}
                onOpenChange={setFormOpen}
                title={editingItem ? `编辑${entityName}` : `新增${entityName}`}
                description={editingItem ? `修改${entityName}信息` : `填写${entityName}信息`}
                fields={fields}
                formData={formData}
                onFormChange={setFormData}
                onSubmit={handleSubmit}
                submitting={submitting}
                submitText={editingItem ? '保存修改' : '创建'}
            />

            {/* 删除确认 */}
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
                            onClick={handleConfirmDelete}
                            disabled={deleting}
                            className="bg-destructive hover:bg-destructive/90"
                        >
                            {deleting && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
                            确认删除
                        </AlertDialogAction>
                    </AlertDialogFooter>
                </AlertDialogContent>
            </AlertDialog>
        </div>
    );
}
