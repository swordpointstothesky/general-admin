import { createContext, useCallback, useContext, useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import api from '@/api';

export const CURRENT_SYSTEM_KEY = 'current-system-id';

/** 「全部系统」虚拟系统 ID：不发送系统上下文，可跨系统查看菜单与数据 */
export const ALL_SYSTEM_ID = 0;

export const ALL_SYSTEM: AppSystem = {
    id: ALL_SYSTEM_ID,
    code: 'all',
    name: '全部系统',
    description: '汇总查看所有系统菜单与数据（只读）',
    icon: 'Layers',
    homePath: '/dashboard',
    sortOrder: 0,
};

export interface AppSystem {
    id: number;
    code: string;
    name: string;
    description?: string | null;
    icon?: string | null;
    homePath: string;
    sortOrder: number;
}

interface SystemContextValue {
    systems: AppSystem[];
    currentSystem: AppSystem | null;
    loading: boolean;
    reload: () => Promise<AppSystem[]>;
    switchSystem: (id: number) => void;
}

const SystemContext = createContext<SystemContextValue | undefined>(undefined);

function readStoredId(): number {
    const raw = localStorage.getItem(CURRENT_SYSTEM_KEY);
    if (raw === null) return ALL_SYSTEM_ID;
    const id = Number(raw);
    return Number.isFinite(id) && id >= 0 ? id : ALL_SYSTEM_ID;
}

export function SystemProvider({ children }: { children: ReactNode }) {
    const [systems, setSystems] = useState<AppSystem[]>([]);
    const [currentId, setCurrentId] = useState<number>(readStoredId);
    const [loading, setLoading] = useState(true);

    const reload = useCallback(async () => {
        const token = localStorage.getItem('token');
        if (!token) {
            setSystems([]);
            setLoading(false);
            return [];
        }

        try {
            const res = await api.get('/api/systems/my');
            const list: AppSystem[] = Array.isArray(res.data) ? res.data : [];
            setSystems(list);

            const stored = readStoredId();

            // 已选择「全部系统」
            if (stored === ALL_SYSTEM_ID) {
                localStorage.setItem(CURRENT_SYSTEM_KEY, String(ALL_SYSTEM_ID));
                setCurrentId(ALL_SYSTEM_ID);
                return list;
            }

            // 校验本地保存的具体系统是否仍可访问
            const valid = list.find((s) => s.id === stored);
            if (valid) {
                setCurrentId(valid.id);
                return list;
            }

            // 保存的系统已失效：回退到第一个系统
            if (list[0]) {
                localStorage.setItem(CURRENT_SYSTEM_KEY, String(list[0].id));
                setCurrentId(list[0].id);
            } else {
                localStorage.setItem(CURRENT_SYSTEM_KEY, String(ALL_SYSTEM_ID));
                setCurrentId(ALL_SYSTEM_ID);
            }
            return list;
        } catch {
            return [];
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        reload();
    }, [reload]);

    const switchSystem = useCallback((id: number) => {
        // 全部系统：不发送 X-System-Id，菜单与数据均不过滤
        if (id === ALL_SYSTEM_ID) {
            localStorage.setItem(CURRENT_SYSTEM_KEY, String(ALL_SYSTEM_ID));
            localStorage.removeItem('open-tabs');
            setCurrentId(ALL_SYSTEM_ID);
            window.location.href = '/dashboard';
            return;
        }

        const target = systems.find((s) => s.id === id);
        if (!target) return;

        localStorage.setItem(CURRENT_SYSTEM_KEY, String(id));
        localStorage.removeItem('open-tabs');
        setCurrentId(id);
        // 整页跳转，确保请求头、菜单、标签页全部按新系统重新加载
        window.location.href = target.homePath || '/dashboard';
    }, [systems]);

    const currentSystem =
        currentId === ALL_SYSTEM_ID
            ? ALL_SYSTEM
            : systems.find((s) => s.id === currentId) ?? null;

    return (
        <SystemContext.Provider value={{ systems, currentSystem, loading, reload, switchSystem }}>
            {children}
        </SystemContext.Provider>
    );
}

export function useSystem() {
    const context = useContext(SystemContext);
    if (context === undefined) {
        throw new Error('useSystem must be used within a SystemProvider');
    }
    return context;
}
