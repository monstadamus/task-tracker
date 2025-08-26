import { useState } from "react";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../../contexts/AuthContext";

const Sidebar = () => {
  const [isCollapsed, setIsCollapsed] = useState(false);
  const location = useLocation();
  const navigate = useNavigate();
  const { user, logout } = useAuth();

  const menuItems = [
    { path: "/", label: "Главная"},
    { path: "/projects", label: "Проекты"},
    { path: "/profile", label: "Профиль"},
    { path: "/settings", label: "Настройки"},
  ];

  const handleLogout = () => {
    logout();
    navigate("/login");
  };

  return (
    <aside
      className={`bg-white transition-all duration-300 ${
        isCollapsed ? "w-16" : "w-64"
      } h-screen flex flex-col border-r border-gray-200 flex-shrink-0`}
    >
      {/* Заголовок */}
      <div className="p-4 flex items-center justify-between">
        {!isCollapsed && (
          <h2 className="text-xl font-bold text-black ">Task Tracker</h2>
        )}
        <button
          onClick={() => setIsCollapsed(!isCollapsed)}
          className="p-2 hover:bg-gray-200 rounded"
        >
          {isCollapsed ? ">" : "<"}
        </button>
      </div>

      {/* Меню */}
      <nav className="flex-1 p-4">
        <ul className="space-y-2">
          {menuItems.map((item) => (
            <li key={item.path}>
              <Link
                to={item.path}
                className={`flex items-center p-1 rounded-lg transition-colors ${
                  location.pathname === item.path
                    ? "bg-blue-600 text-white"
                    : "hover:bg-gray-300 text-black"
                }`}
              >
                <span className="text-xl mr-3"></span>
                {!isCollapsed && <span>{item.label}</span>}
              </Link>
            </li>
          ))}
        </ul>
      </nav>

      {/* Футер
      {!isCollapsed && (
        <div className="p-4 border-t border-gray-700 text-sm text-gray-400">
          © 2024 Task Tracker
        </div>
      )} */}
    </aside>
  );
};

export default Sidebar;
