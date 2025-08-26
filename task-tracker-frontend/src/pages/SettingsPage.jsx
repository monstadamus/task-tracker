import { useState } from 'react';
import Sidebar from '../components/Layout/Sidebar';
import Header from '../components/Layout/Header';

const SettingsPage = () => {
  const [activeTab, setActiveTab] = useState('account');
  const [theme, setTheme] = useState('light');

  const tabs = [
    { id: 'account', label: 'Аккаунт'},
    { id: 'notifications', label: 'Уведомления'},
    { id: 'appearance', label: 'Внешний вид'},
    { id: 'about', label: 'О приложении'}
  ];

  const handleThemeChange = (newTheme) => {
    setTheme(newTheme);
    // Здесь будет логика применения темы
    console.log('Тема изменена на:', newTheme);
  };

  const renderTabContent = () => {
    switch (activeTab) {
      case 'account':
        return (
          <div className="space-y-6">
            <div>
              <h3 className="text-lg font-semibold text-gray-800 mb-4">Основные настройки</h3>
              <div className="bg-gray-50 p-4 rounded-lg">
                <p className="text-gray-600">Здесь будут настройки вашего аккаунта</p>
              </div>
            </div>
            
            <div>
              <h3 className="text-lg font-semibold text-gray-800 mb-4">Безопасность</h3>
              <div className="bg-gray-50 p-4 rounded-lg">
                <p className="text-gray-600">Настройки безопасности и пароля</p>
              </div>
            </div>
          </div>
        );

      case 'notifications':
        return (
          <div className="space-y-6">
            <h3 className="text-lg font-semibold text-gray-800 mb-4">Настройки уведомлений</h3>
            <div className="bg-gray-50 p-4 rounded-lg">
              <p className="text-gray-600">Управление email-уведомлениями и push-сообщениями</p>
            </div>
          </div>
        );

      case 'appearance':
        return (
          <div className="space-y-6">
            {/* Настройки темы */}
            <div>
              <h3 className="text-lg font-semibold text-gray-800 mb-4">Тема оформления</h3>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div 
                  className={`p-4 border-2 rounded-lg cursor-pointer transition-all ${
                    theme === 'light' 
                      ? 'border-blue-500 bg-blue-50' 
                      : 'border-gray-200 bg-white hover:border-gray-300'
                  }`}
                  onClick={() => handleThemeChange('light')}
                >
                  <div className="flex items-center space-x-3">
                    <div className="w-6 h-6 bg-white border-2 border-gray-300 rounded"></div>
                    <div>
                      <h4 className="font-medium text-gray-800">Светлая</h4>
                      <p className="text-sm text-gray-600">Яркая и чистая тема</p>
                    </div>
                  </div>
                </div>

                <div 
                  className={`p-4 border-2 rounded-lg cursor-pointer transition-all ${
                    theme === 'dark' 
                      ? 'border-blue-500 bg-blue-50' 
                      : 'border-gray-200 bg-white hover:border-gray-300'
                  }`}
                  onClick={() => handleThemeChange('dark')}
                >
                  <div className="flex items-center space-x-3">
                    <div className="w-6 h-6 bg-gray-800 border-2 border-gray-700 rounded"></div>
                    <div>
                      <h4 className="font-medium text-gray-800">Тёмная</h4>
                      <p className="text-sm text-gray-600">Комфортная для глаз</p>
                    </div>
                  </div>
                </div>

                <div 
                  className={`p-4 border-2 rounded-lg cursor-pointer transition-all ${
                    theme === 'auto' 
                      ? 'border-blue-500 bg-blue-50' 
                      : 'border-gray-200 bg-white hover:border-gray-300'
                  }`}
                  onClick={() => handleThemeChange('auto')}
                >
                  <div className="flex items-center space-x-3">
                    <div className="w-6 h-6 bg-gradient-to-r from-white to-gray-800 border-2 border-gray-300 rounded"></div>
                    <div>
                      <h4 className="font-medium text-gray-800">Системная</h4>
                      <p className="text-sm text-gray-600">Следует настройкам системы</p>
                    </div>
                  </div>
                </div>
              </div>
            </div>


            {/* Дополнительные настройки */}
            <div>
              <h3 className="text-lg font-semibold text-gray-800 mb-4">Дополнительно</h3>
              <div className="space-y-3">
                <div className="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
                  <div>
                    <h4 className="font-medium text-gray-800">Компактный режим</h4>
                    <p className="text-sm text-gray-600">Уменьшить отступы и размеры</p>
                  </div>
                  <label className="relative inline-flex items-center cursor-pointer">
                    <input type="checkbox" className="sr-only peer" />
                    <div className="w-11 h-6 bg-gray-200 peer-focus:outline-none rounded-full peer peer-checked:after:translate-x-full after:content-[''] after:absolute after:top-[2px] after:left-[2px] after:bg-white after:border-gray-300 after:border after:rounded-full after:h-5 after:w-5 after:transition-all peer-checked:bg-blue-600"></div>
                  </label>
                </div>

                <div className="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
                  <div>
                    <h4 className="font-medium text-gray-800">Анимации</h4>
                    <p className="text-sm text-gray-600">Включить плавные переходы</p>
                  </div>
                  <label className="relative inline-flex items-center cursor-pointer">
                    <input type="checkbox" defaultChecked className="sr-only peer" />
                    <div className="w-11 h-6 bg-gray-200 peer-focus:outline-none rounded-full peer peer-checked:after:translate-x-full after:content-[''] after:absolute after:top-[2px] after:left-[2px] after:bg-white after:border-gray-300 after:border after:rounded-full after:h-5 after:w-5 after:transition-all peer-checked:bg-blue-600"></div>
                  </label>
                </div>
              </div>
            </div>
          </div>
        );

      case 'about':
        return (
          <div className="space-y-6">
            <div>
              <h3 className="text-lg font-semibold text-gray-800 mb-4">О приложении</h3>
              <div className="bg-gray-50 p-6 rounded-lg text-center">
                <div className="text-4xl mb-4">📊</div>
                <h4 className="text-xl font-bold text-gray-800 mb-2">Task Tracker</h4>
                <p className="text-gray-600 mb-4">Версия 0.0.1</p>
                <p className="text-sm text-gray-500">
                  Система управления проектами и задачами
                </p>
              </div>
            </div>

            <div>
              <h3 className="text-lg font-semibold text-gray-800 mb-4">Контакты</h3>
              <div className="bg-gray-50 p-4 rounded-lg">
                <p className="text-gray-600">Поддержка: support@tasktracker.ru</p>
                <p className="text-gray-600 mt-2">Телефон: +7 (999) 123-45-67</p>
              </div>
            </div>
          </div>
        );

      default:
        return null;
    }
  };

  return (
    <div className="flex h-screen bg-gray-100">
      <Sidebar />
      
      <div className="flex-1 flex flex-col">
        <Header mode="settings" />
        
        <main className="flex-1 p-6 overflow-auto">
          <div className="max-w-4xl mx-auto">
            <div className="bg-white rounded-lg shadow-md overflow-hidden">
              {/* Заголовок */}
              <div className="border-b border-gray-200 p-6">
                <h1 className="text-2xl font-bold text-gray-800 mb-2">Настройки</h1>
                <p className="text-gray-600">Управление настройками приложения</p>
              </div>

              {/* Вкладки */}
              <div className="border-b border-gray-200">
                <nav className="flex space-x-8 px-6">
                  {tabs.map((tab) => (
                    <button
                      key={tab.id}
                      onClick={() => setActiveTab(tab.id)}
                      className={`py-4 px-1 border-b-2 font-medium text-sm flex items-center space-x-2 transition-colors ${
                        activeTab === tab.id
                          ? 'border-blue-500 text-blue-600'
                          : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300'
                      }`}
                    >
                      <span>{tab.icon}</span>
                      <span>{tab.label}</span>
                    </button>
                  ))}
                </nav>
              </div>

              {/* Контент вкладки */}
              <div className="p-6">
                {renderTabContent()}
              </div>
            </div>
          </div>
        </main>
      </div>
    </div>
  );
};

export default SettingsPage;