import type { ReactNode } from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import Login from './pages/Login';
import Dashboard from './pages/Dashboard';
import Users from './pages/Users';
import Roles from './pages/Roles';
import Logs from './pages/Logs';
import Profile from './pages/Profile';
import Generator from './pages/Generator';
import Students from './pages/Students';
import Teachers from './pages/Teachers';
import Dict from './pages/Dict';
import Layout from './components/Layout';
import Chat from './pages/Chat';
import Menu from './pages/Menu';
import MasterData from './pages/erp/MasterData';
import Purchase from './pages/erp/Purchase';
import Sales from './pages/erp/Sales';
import Inventory from './pages/erp/Inventory';
import Warehouse from './pages/erp/Warehouse';
import Bom from './pages/erp/Bom';
import ErpReport from './pages/erp/Report';
import WorkOrders from './pages/mes/WorkOrders';
import Equipment from './pages/mes/Equipment';
import Trace from './pages/mes/Trace';
import ProcessReport from './pages/mes/ProcessReport';
import Scheduling from './pages/mes/Scheduling';
import EquipmentCheck from './pages/mes/EquipmentCheck';
import MesDashboard from './pages/mes/Dashboard';
import ScadaRealtime from './pages/scada/Realtime';
import ScadaAlarm from './pages/scada/Alarm';
import ScadaHistory from './pages/scada/History';
import { PermissionProvider } from './contexts/PermissionContext';
import { SystemProvider } from './contexts/SystemContext';
import { ThemeProvider } from './contexts/ThemeContext';
import { TooltipProvider } from '@/components/ui/tooltip';
import { SettingsProvider } from './contexts/SettingsContext';
import { SettingsButton } from './components/settings/SettingsButton';
import Notifications from './pages/Notifications';

function PrivateRoute({ children }: { children: ReactNode }) {
    const token = localStorage.getItem('token');
    return token ? <>{children}</> : <Navigate to="/login" replace />;
}

function App() {
    return (
        <SettingsProvider>
            <ThemeProvider>
                <TooltipProvider>
                    <PermissionProvider>
                        <SystemProvider>
                        <BrowserRouter>
                            <Routes>
                                <Route path="/login" element={<Login />} />
                                <Route
                                    element={
                                        <PrivateRoute>
                                            <Layout />
                                        </PrivateRoute>
                                    }
                                >
                                    <Route path="/dashboard" element={<Dashboard />} />
                                    <Route path="/users" element={<Users />} />
                                    <Route path="/roles" element={<Roles />} />
                                    <Route path="/logs" element={<Logs />} />
                                    <Route path="/profile" element={<Profile />} />
                                    <Route path="/generator" element={<Generator />} />
                                    <Route path="/students" element={<Students />} />
                                    <Route path="/teachers" element={<Teachers />} />
                                    <Route path="/dict" element={<Dict />} />
                                    <Route path="/notifications" element={<Notifications />} />
                                    <Route path="/chat" element={<Chat />} />
                                    <Route path="/menus" element={<Menu />} />
                                    {/* ERP 模块 */}
                                    <Route path="/erp/master-data" element={<MasterData />} />
                                    <Route path="/erp/purchase" element={<Purchase />} />
                                    <Route path="/erp/sales" element={<Sales />} />
                                    <Route path="/erp/inventory" element={<Inventory />} />
                                    <Route path="/erp/warehouse" element={<Warehouse />} />
                                    <Route path="/erp/bom" element={<Bom />} />
                                    <Route path="/erp/report" element={<ErpReport />} />
                                    {/* MES 模块 */}
                                    <Route path="/mes/work-orders" element={<WorkOrders />} />
                                    <Route path="/mes/equipment" element={<Equipment />} />
                                    <Route path="/mes/trace" element={<Trace />} />
                                    <Route path="/mes/process-report" element={<ProcessReport />} />
                                    <Route path="/mes/scheduling" element={<Scheduling />} />
                                    <Route path="/mes/equipment-check" element={<EquipmentCheck />} />
                                    <Route path="/mes/dashboard" element={<MesDashboard />} />
                                    {/* SCADA 模块 */}
                                    <Route path="/scada/realtime" element={<ScadaRealtime />} />
                                    <Route path="/scada/alarm" element={<ScadaAlarm />} />
                                    <Route path="/scada/history" element={<ScadaHistory />} />
                                    {/* 仪表盘子页面 */}
                                    <Route path="/dashboard/monitor" element={<div className="p-6"><h1 className="text-xl font-bold">监控页</h1><p className="text-muted-foreground mt-2">开发中...</p></div>} />
                                    <Route path="/dashboard/workplace" element={<div className="p-6"><h1 className="text-xl font-bold">工作台</h1><p className="text-muted-foreground mt-2">开发中...</p></div>} />
                                </Route>
                                <Route path="*" element={<Navigate to="/login" replace />} />
                            </Routes>
                            {/* ✅ 全局悬浮按钮 */}
                            <SettingsButton />
                        </BrowserRouter>
                        </SystemProvider>
                    </PermissionProvider>
                </TooltipProvider>
            </ThemeProvider>
        </SettingsProvider>

    );
}

export default App;