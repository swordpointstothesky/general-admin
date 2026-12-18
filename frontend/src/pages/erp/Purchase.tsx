import { OrderPage } from './OrderPage';

export default function Purchase() {
    return (
        <OrderPage
            entityName="采购订单"
            apiPath="/api/erp/purchase-orders"
            permissionPrefix="erp:purchase"
            partyLabel="供应商"
            partyKey="supplierId"
            partyNameKey="supplierName"
            partyApiPath="/api/erp/suppliers"
            partyStatuses={{
                draft: { label: '草稿', variant: 'secondary' },
                ordered: { label: '已下单', variant: 'default' },
                received: { label: '已入库', variant: 'outline' },
                cancelled: { label: '已取消', variant: 'destructive' },
            }}
            orderActionLabel="下单"
            fulfillStatus="received"
            fulfillLabel="入库"
            revokeLabel="撤销入库"
            createText="新增采购订单"
            emptyText="暂无采购订单"
        />
    );
}
