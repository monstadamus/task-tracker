import { useState, useEffect } from "react";
import { useAuth } from "../contexts/AuthContext";
import Sidebar from "../components/Layout/Sidebar";
import Header from "../components/Layout/Header";
import LogoutConfirmation from "../components/Auth/LogOutConfirmation";
import { userService } from "../services/userService";

const ProfilePage = () => {
  const { user } = useAuth();
  const [isEditing, setIsEditing] = useState(false);
  const [showLogoutConfirm, setShowLogoutConfirm] = useState(false);
  const [userData, setUserData] = useState({
    name: "",
    email: "",
  });
  const [stats, setStats] = useState({
    totalProjects: 0,
    activeProjects: 0,
    completedProjects: 0,
    inactiveProjects: 0,
  });
  const [loading, setLoading] = useState(true);
  const [statsLoading, setStatsLoading] = useState(true);

  useEffect(() => {
    if (user) {
      setUserData({
        name: user.name || user.email,
        email: user.email || "",
      });
      loadUserStats();
      setLoading(false);
    }
  }, [user]);

  const loadUserStats = async () => {
    try {
      setStatsLoading(true);
      const statsData = await userService.getUserStats(user.userId);
      setStats(statsData);
    } catch (error) {
      console.error("Error loading user stats:", error);
    } finally {
      setStatsLoading(false);
    }
  };

  const handleSave = async () => {
    try {
      setLoading(true);
      await userService.updateUserProfile(user.userId, {
        name: userData.name,
      });
      setIsEditing(false);
    } catch (error) {
      console.error("Error updating profile:", error);
    } finally {
      setLoading(false);
    }
  };

  const handleCancel = () => {
    setUserData({
      name: user?.name || user?.email || "",
      email: user?.email || "",
    });
    setIsEditing(false);
  };

  const confirmLogout = () => {
    setShowLogoutConfirm(true);
  };

  const cancelLogout = () => {
    setShowLogoutConfirm(false);
  };

  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleDateString("ru-RU");
  };

  if (loading) {
    return (
      <div className="flex h-screen bg-gray-50">
        <Sidebar />
        <div className="flex-1 flex items-center justify-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
        </div>
      </div>
    );
  }

  return (
    <>
      <div className="flex h-screen bg-gray-50">
        <Sidebar />

        <div className="flex-1 flex flex-col">
          <Header mode="profile" />
          <main className="flex-1 p-6 overflow-auto">
            <div className="max-w-4xl mx-auto">
              <div className="bg-white rounded-lg shadow-md p-6">
                <h1 className="text-2xl font-bold text-gray-800 mb-6">
                  Профиль пользователя
                </h1>

                <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
                  <div className="lg:col-span-1">
                    <div className="text-center">
                      <div className="w-32 h-32 bg-blue-500 rounded-full mx-auto mb-4 flex items-center justify-center text-white text-4xl font-bold">
                        {user?.name?.charAt(0)?.toUpperCase() ||
                          user?.email?.charAt(0)?.toUpperCase()}
                      </div>

                      <h2 className="text-xl font-semibold text-gray-800 mb-2">
                        {user?.name}
                      </h2>

                      <p className="text-gray-600 mb-4">{user?.email}</p>

                      <div className="bg-blue-50 border border-blue-200 rounded-lg p-3 mb-4">
                        <p className="text-sm text-blue-800">
                          Участник с {formatDate(user?.createdDate)}
                        </p>
                      </div>

                      <button
                        onClick={confirmLogout}
                        className="w-full bg-red-600 hover:bg-red-700 text-white py-2 px-4 rounded-lg transition-colors"
                      >
                        Выйти из аккаунта
                      </button>
                    </div>
                  </div>

                  <div className="lg:col-span-2">
                    {/* Основная информация */}
                    <div className="border-b border-gray-200 pb-4 mb-6">
                      <h3 className="text-lg font-semibold text-gray-800">
                        Основная информация
                      </h3>
                    </div>

                    <form className="space-y-4">
                      <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">
                          Имя
                        </label>
                        <input
                          type="text"
                          name="name"
                          value={userData.name}
                          onChange={(e) =>
                            setUserData({ ...userData, name: e.target.value })
                          }
                          disabled={!isEditing}
                          className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 disabled:bg-gray-100 disabled:cursor-not-allowed"
                        />
                      </div>

                      <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">
                          Email
                        </label>
                        <input
                          type="email"
                          name="email"
                          value={userData.email}
                          onChange={(e) =>
                            setUserData({ ...userData, email: e.target.value })
                          }
                          disabled={!isEditing}
                          className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 disabled:bg-gray-100 disabled:cursor-not-allowed"
                        />
                      </div>

                      <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">
                          Роль
                        </label>
                        <input
                          type="text"
                          value={
                            user?.role === "Admin"
                              ? "Администратор"
                              : "Пользователь"
                          }
                          disabled
                          className="w-full px-3 py-2 border border-gray-300 rounded-md bg-gray-100 cursor-not-allowed"
                        />
                      </div>

                      {isEditing ? (
                        <div className="flex space-x-3 pt-4">
                          <button
                            type="button"
                            onClick={handleSave}
                            disabled={loading}
                            className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 disabled:bg-gray-400"
                          >
                            {loading ? "Сохранение..." : "Сохранить"}
                          </button>
                          <button
                            type="button"
                            onClick={handleCancel}
                            className="px-4 py-2 text-gray-600 hover:text-gray-800"
                          >
                            Отмена
                          </button>
                        </div>
                      ) : (
                        <button
                          type="button"
                          onClick={() => setIsEditing(true)}
                          className="px-4 py-2 bg-green-600 text-white rounded hover:bg-green-700"
                        >
                          Редактировать профиль
                        </button>
                      )}
                    </form>

                    {/* Статистика */}
                    <div className="mt-8 pt-6 border-t border-gray-200">
                      <h3 className="text-lg font-semibold text-gray-800 mb-4">
                        Статистика
                      </h3>

                      {statsLoading ? (
                        <div className="flex justify-center">
                          <div className="animate-spin rounded-full h-6 w-6 border-b-2 border-blue-600"></div>
                        </div>
                      ) : (
                        <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
                          <div className="bg-blue-50 p-4 rounded-lg text-center">
                            <div className="text-2xl font-bold text-blue-600">
                              {stats.totalProjects}
                            </div>
                            <div className="text-sm text-gray-600">
                              Проектов
                            </div>
                          </div>

                          <div className="bg-green-50 p-4 rounded-lg text-center">
                            <div className="text-2xl font-bold text-green-600">
                              {stats.activeProjects}
                            </div>
                            <div className="text-sm text-gray-600">
                              Активных
                            </div>
                          </div>

                          <div className="bg-yellow-50 p-4 rounded-lg text-center">
                            <div className="text-2xl font-bold text-yellow-600">
                              {stats.completedProjects}
                            </div>
                            <div className="text-sm text-gray-600">
                              Завершено
                            </div>
                          </div>

                          <div className="bg-red-50 p-4 rounded-lg text-center">
                            <div className="text-2xl font-bold text-red-600">
                              {stats.inactiveProjects}
                            </div>
                            <div className="text-sm text-gray-600">
                              На паузе
                            </div>
                          </div>
                        </div>
                      )}
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </main>
        </div>
      </div>

      <LogoutConfirmation isOpen={showLogoutConfirm} onCancel={cancelLogout} />
    </>
  );
};

export default ProfilePage;
