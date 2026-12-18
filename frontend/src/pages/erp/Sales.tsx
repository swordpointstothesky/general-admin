import { OrderPage } from './OrderPage';

export default function Sales() {
    return (
        <OrderPage
            entityName="销售订单"
            apiPath="/api/erp/sales-orders"
            permissionPrefix="erp:sales"
            partyLabel="客户"
            partyKey="customerId"
            partyNameKey="customerName"
            partyApiPath="/api/erp/customers"
            partyStatuses={{
                draft: { label: '草稿', variant: 'secondary' },
                ordered: { label: '已确认', variant: 'default' },
                shipped: { label: '已出库', variant: 'outline' },
                cancelled: { label: '已取消', variant: 'destructive' },
            }}
            orderActionLabel="确认"
            fulfillStatus="shipped"
            fulfillLabel="出库"
            revokeLabel="撤销出库"
            createText="新增销售订单"
            emptyText="暂无销售订单"
        />
    );
}
