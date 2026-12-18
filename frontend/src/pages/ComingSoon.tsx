import { Construction } from 'lucide-react';

/**
 * 功能模块占位页：菜单里已配置、但业务页面尚未接入时使用
 */
export default function ComingSoon({ title }: { title: string }) {
    return (
        <div className="flex h-full flex-col items-center justify-center gap-3 p-6 text-center">
            <div className="flex h-12 w-12 items-center justify-center rounded-xl bg-primary/10 text-primary">
                <Construction className="h-6 w-6" />
            </div>
            <h2 className="text-lg font-semibold">{title}</h2>
            <p className="text-sm text-muted-foreground">
                该功能模块正在建设中，接入业务接口后即可使用。
            </p>
        </div>
    );
}
