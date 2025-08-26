import { useState, useRef, useEffect } from "react";
import { useAuth } from "../../contexts/AuthContext";
import { useNavigate } from "react-router-dom";
import LogoutConfirmation from "../Auth/LogOutConfirmation";
import NotificationBell from "../Notifications/NotificationBell";

const Header = ({ mode = "home", stats = {}, lastUpdated }) => {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const [showLogoutConfirm, setShowLogoutConfirm] = useState(false);
  const menuRef = useRef(null);

  useEffect(() => {
    const handleClickOutside = (event) => {
      if (menuRef.current && !menuRef.current.contains(event.target)) {
        setIsMenuOpen(false);
      }
    };

    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  const handleUserMenuClick = () => {
    setIsMenuOpen(!isMenuOpen);
  };

  const handleProfile = () => {
    navigate("/profile");
    setIsMenuOpen(false);
  };

  const handleSettings = () => {
    navigate("/settings");
    setIsMenuOpen(false);
  };

  const confirmLogout = () => {
    setShowLogoutConfirm(true);
    setIsMenuOpen(false);
  };

  const cancelLogout = () => {
    setShowLogoutConfirm(false);
  };

  const renderHeaderContent = () => {
    switch (mode) {
      case "settings":
        return (
          <div className="text-gray-800 flex-1">
            <h1 className="text-2xl font-bold">Настройки</h1>
            <p className="text-sm text-gray-600">
              Управление настройками приложения
            </p>
          </div>
        );

      case "profile":
        return (
          <div className="text-gray-800 flex-1">
            <h1 className="text-2xl font-bold">Профиль</h1>
            <p className="text-sm text-gray-600">Управление вашим аккаунтом</p>
          </div>
        );

      case "project":
        return (
          <div className="flex-1 flex items-center justify-betwee pl-2">
            {/* Левая часть с датой */}
            {lastUpdated && (
              <div className="text-sm text-gray-500">
                <div>Последнее обновление</div>
                <div className="font-medium text-gray-800">
                  {new Date(lastUpdated).toLocaleDateString("ru-RU")}
                </div>
              </div>
            )}
            <div></div>
          </div>
        );

      case "projects":
        return (
          <div className="text-gray-800 flex-1">
            <h1 className="text-2xl font-bold">Проекты</h1>
            <p className="text-sm text-gray-600">
              Проектов: {stats.totalProjects || 0} | Активных:{" "}
              {stats.activeProjects || 0}
            </p>
          </div>
        );

      case "home":
      default:
        return (
          <div className="text-gray-800 flex-1">
            <h1 className="text-2xl font-bold">Главная</h1>
            <p className="text-sm text-gray-600">
              Обзор активности и уведомлений
            </p>
          </div>
        );
    }
  };

  return (
    <>
      <header className="bg-gray-100 p-4 flex justify-between items-center min-h-[80px]">
        {renderHeaderContent()}

        <div className="flex items-center space-x-4 pr-5">
          <NotificationBell />

          <div className="pr-5 relative" ref={menuRef}>
            <button
              onClick={handleUserMenuClick}
              className="flex items-center space-x-3 p-2 rounded-lg hover:bg-gray-200 transition-colors cursor-pointer border border-transparent hover:border-gray-300"
            >
              <div className="text-right">
                <div className="font-semibold text-gray-800 text-sm">
                  {user?.name}
                </div>
                <div className="text-xs text-gray-600">
                  {user?.role === "Admin" ? "Администратор" : "Пользователь"}
                </div>
              </div>

              <div className="w-10 h-10 bg-blue-500 rounded-full flex items-center justify-center text-white font-semibold">
                {user?.name?.charAt(0)?.toUpperCase() ||
                  user?.email?.charAt(0)?.toUpperCase()}
              </div>

              <svg
                className={`w-4 h-4 text-gray-500 transition-transform ${
                  isMenuOpen ? "rotate-180" : ""
                }`}
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth="2"
                  d="M19 9l-7 7-7-7"
                />
              </svg>
            </button>

            {isMenuOpen && (
              <div className="absolute right-0 top-full mt-2 w-56 bg-white rounded-lg shadow-lg border border-gray-200 py-1 z-50">
                <div className="px-4 py-2 border-b border-gray-100">
                  <div className="font-medium text-gray-800">{user?.name}</div>
                  <div className="text-sm text-gray-600 truncate">
                    {user?.email}
                  </div>
                </div>

                <button
                  onClick={handleProfile}
                  className="w-full text-left px-4 py-2 text-sm text-gray-700 hover:bg-gray-100 transition-colors flex items-center gap-2"
                >
                  Мой профиль
                </button>

                <button
                  onClick={handleSettings}
                  className="w-full text-left px-4 py-2 text-sm text-gray-700 hover:bg-gray-100 transition-colors flex items-center gap-2"
                >
                  Настройки
                </button>

                <div className="border-t border-gray-100 my-1"></div>

                <button
                  onClick={confirmLogout}
                  className="w-full text-left px-4 py-2 text-sm text-red-600 hover:bg-red-50 transition-colors flex items-center gap-2"
                >
                  Выйти
                </button>
              </div>
            )}
          </div>
        </div>
      </header>

      <LogoutConfirmation isOpen={showLogoutConfirm} onCancel={cancelLogout} />
    </>
  );
};

export default Header;
