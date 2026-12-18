import { useLocation } from 'react-router-dom';
import { Fragment, useState, useRef, useEffect } from 'react';
import { SidebarTrigger } from '@/components/ui/sidebar';
import { Separator } from '@/components/ui/separator';
import {
    Breadcrumb,
    BreadcrumbItem,
    BreadcrumbList,
    BreadcrumbPage,
    BreadcrumbSeparator,
} from '@/components/ui/breadcrumb';
import { Button } from '@/components/ui/button';
import { Search, Moon, Sun, Maximize, Globe, ChevronDown, Check } from 'lucide-react';
import * as LucideIcons from 'lucide-react';
import { UserDropdown } from './UserDropdown';
import { useSettings } from '@/contexts/SettingsContext';
import { NotificationBell } from './NotificationBell';
import { useSystem, ALL_SYSTEM } from '@/contexts/SystemContext';

const breadcrumbMap: Record<string, string[]> = {
    '/dashboard': ['仪表盘'],
    '/dashboard/monitor': ['仪表盘', '监控页'],
    '/dashboard/workplace': ['仪表盘', '工作台'],
    '/users': ['系统管理', '用户管理'],
    '/roles': ['系统管理', '角色管理'],
    '/menus': ['系统管理', '菜单管理'],
    '/generator': ['开发工具', '代码生成器'],
    '/logs': ['日志管理', '操作日志'],
    '/students': ['业务管理', '学生管理'],
    '/teachers': ['业务管理', '老师管理'],
    '/erp/master-data': ['业务管理', '基础资料'],
    '/erp/purchase': ['业务管理', '采购管理'],
    '/erp/sales': ['业务管理', '销售管理'],
    '/erp/inventory': ['业务管理', '库存管理'],
    '/mes/work-orders': ['生产制造', '生产工单'],
    '/mes/equipment': ['生产制造', '设备监控'],
    '/mes/trace': ['生产制造', '质量追溯'],
    '/scada/realtime': ['设备监控大屏', '实时监控'],
    '/scada/alarm': ['设备监控大屏', '报警中心'],
    '/scada/history': ['设备监控大屏', '历史曲线'],
    '/profile': ['个人中心'],
    '/notifications': ['系统管理', '通知管理'],
};

interface HeaderProps {
    username: string;
    email?: string;
    roles: string[];
    onLogout: () => void;
    avatar?: string | null;
}

export function Header({ username, email, roles, onLogout, avatar }: HeaderProps) {
    const location = useLocation();
    const breadcrumbs = breadcrumbMap[location.pathname] || ['首页'];

    const [searchOpen, setSearchOpen] = useState(false);
    const searchRef = useRef<HTMLDivElement>(null);

    // 子系统切换
    const { systems, currentSystem, switchSystem } = useSystem();
    const [systemOpen, setSystemOpen] = useState(false);
    const systemRef = useRef<HTMLDivElement>(null);
    // 顶部固定提供「全部系统」，用于跨系统汇总查看
    const systemOptions = [ALL_SYSTEM, ...systems];

    const { settings, updateSettings } = useSettings();

    // 判断当前是否深色
    const isDark = settings.themeMode === 'dark';

    // 点击外部关闭
    useEffect(() => {
        const handler = (e: MouseEvent) => {
            if (searchRef.current && !searchRef.current.contains(e.target as Node)) {
                setSearchOpen(false);
            }
            if (systemRef.current && !systemRef.current.contains(e.target as Node)) {
                setSystemOpen(false);
            }
        };
        document.addEventListener('mousedown', handler);
        return () => document.removeEventListener('mousedown', handler);
    }, []);

    const renderSystemIcon = (name?: string | null) => {
        if (!name) return null;
        const IconCmp = (LucideIcons as any)[name];
        return IconCmp ? <IconCmp className="h-4 w-4" /> : null;
    };

    const toggleFullscreen = () => {
        if (document.fullscreenElement) {
            document.exitFullscreen();
        } else {
            document.documentElement.requestFullscreen();
        }
    };

    const toggleTheme = () => {
        updateSettings({
            themeMode: settings.themeMode === 'dark' ? 'light' : 'dark',
        });
    };

    return (
        <header
            className="flex items-center bg-background justify-between border-b px-4 shrink-0"
            style={{ height: `${settings.headerHeight}px` }}
        >
            {/* 左侧：折叠按钮 + 面包屑 */}
            <div className="flex items-center gap-2">
                <SidebarTrigger className="-ml-1" />
                <Separator orientation="vertical" className="h-4" />

                {/* 子系统切换 */}
                {systems.length > 0 && (
                    <div className="relative" ref={systemRef}>
                        <Button
                            variant="ghost"
                            size="sm"
                            className="h-8 gap-1.5 px-2"
                            onClick={() => setSystemOpen((v) => !v)}
                            title="切换系统"
                        >
                            {renderSystemIcon(currentSystem?.icon)}
                            <span className="text-sm font-medium">{currentSystem?.name || '选择系统'}</span>
                            <ChevronDown className="h-3.5 w-3.5 text-muted-foreground" />
                        </Button>

                        {systemOpen && (
                            <div className="absolute left-0 top-10 z-50 w-60 rounded-md border bg-popover p-1 text-popover-foreground shadow-md">
                                {systemOptions.map((system) => (
                                    <button
                                        key={system.id}
                                        onClick={() => {
                                            setSystemOpen(false);
                                            if (system.id !== currentSystem?.id) switchSystem(system.id);
                                        }}
                                        className="flex w-full items-center gap-2 rounded-sm px-2 py-2 text-left text-sm hover:bg-muted"
                                    >
                                        {renderSystemIcon(system.icon)}
                                        <span className="flex-1">
                                            <span className="block font-medium">{system.name}</span>
                                            {system.description && (
                                                <span className="block text-xs text-muted-foreground">{system.description}</span>
                                            )}
                                        </span>
                                        {system.id === currentSystem?.id && <Check className="h-4 w-4 text-primary" />}
                                    </button>
                                ))}
                            </div>
                        )}
                    </div>
                )}

                {systems.length > 0 && <Separator orientation="vertical" className="h-4" />}

                {settings.showBreadcrumb && (
                    <Breadcrumb>
                        <BreadcrumbList>
                            {breadcrumbs.map((item, index) => {
                                const isLast = index === breadcrumbs.length - 1;
                                return (
                                    <Fragment key={item}>
                                        <BreadcrumbItem>
                                            {isLast ? (
                                                <BreadcrumbPage>{item}</BreadcrumbPage>
                                            ) : (
                                                <span className="text-muted-foreground">{item}</span>
                                            )}
                                        </BreadcrumbItem>
                                        {!isLast && <BreadcrumbSeparator />}
                                    </Fragment>
                                );
                            })}
                        </BreadcrumbList>
                    </Breadcrumb>
                )}
            </div>

            {/* 右侧：功能按钮 */}
            <div className="flex items-center gap-1">
                {/* 搜索 */}
                {settings.enableNotification && (
                    <div className="relative" ref={searchRef}>
                        <Button
                            variant="ghost"
                            size="icon"
                            className="h-8 w-8"
                            title="搜索 (Ctrl+K)"
                            onClick={() => setSearchOpen((v) => !v)}
                        >
                            <Search className="h-4 w-4" />
                        </Button>
                        {searchOpen && (
                            <div className="absolute right-0 top-10 w-80 bg-popover text-popover-foreground border rounded-md shadow-md p-4 z-50">
                                <p className="text-sm text-muted-foreground text-center py-6">
                                    搜索功能开发中...
                                </p>
                            </div>
                        )}
                    </div>
                )}

                {/* 主题切换 */}
                {settings.enableTheme && (
                    <Button
                        variant="ghost"
                        size="icon"
                        className="h-8 w-8"
                        onClick={toggleTheme}
                        title={isDark ? '切换浅色' : '切换深色'}
                    >
                        {isDark ? (
                            <Sun className="h-4 w-4" />
                        ) : (
                            <Moon className="h-4 w-4" />
                        )}
                    </Button>
                )}

                {/* 全屏 */}
                {settings.enableFullscreen && (
                    <Button
                        variant="ghost"
                        size="icon"
                        className="h-8 w-8"
                        onClick={toggleFullscreen}
                        title="全屏"
                    >
                        <Maximize className="h-4 w-4" />
                    </Button>
                )}

                {/* 语言 */}
                {settings.enableI18n && (
                    <Button
                        variant="ghost"
                        size="icon"
                        className="h-8 w-8"
                        title="切换语言"
                    >
                        <Globe className="h-4 w-4" />
                    </Button>
                )}

                {/* 通知 */}
                {settings.enableNotification && <NotificationBell />}

                <Separator orientation="vertical" className="h-6 mx-1" />

                {/* 用户下拉菜单 */}
                <UserDropdown
                    username={username}
                    email={email}
                    roles={roles}
                    onLogout={onLogout}
                    avatar={avatar}
                />
            </div>
        </header>
    );
}