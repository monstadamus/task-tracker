import { useState, useEffect } from 'react';
import { projectService } from '../../services/projectService';

const ProjectSettingsPanel = ({ project, onProjectUpdated, onProjectDeleted }) => {
  const [activeTab, setActiveTab] = useState('general');
  const [loading, setLoading] = useState(false);
  const [deleteLoading, setDeleteLoading] = useState(false);
  const [showDeleteConfirm, setShowDeleteConfirm] = useState(false);
  const [confirmationText, setConfirmationText] = useState('');
  const [deleteError, setDeleteError] = useState('');
  
  // Состояние для формы редактирования
  const [editForm, setEditForm] = useState({
    name: '',
    description: '',
    status: 'Active'
  });
  const [editErrors, setEditErrors] = useState({});

  const MAX_DESCRIPTION_LENGTH = 1000;

  // Инициализация формы при загрузке проекта
  useEffect(() => {
    if (project) {
      setEditForm({
        name: project.name || '',
        description: project.description || '',
        status: project.status || 'Active'
      });
    }
  }, [project]);

  const handleEditChange = (e) => {
    const { name, value } = e.target;
    if (name === 'description' && value.length > MAX_DESCRIPTION_LENGTH) {
      return; 
    }
    
    setEditForm(prev => ({
      ...prev,
      [name]: value
    }));
    if (editErrors[name]) {
      setEditErrors(prev => ({
        ...prev,
        [name]: ''
      }));
    }
  };

  const validateForm = () => {
    const errors = {};
    
    if (!editForm.name.trim()) {
      errors.name = 'Название проекта обязательно';
    } else if (editForm.name.trim().length < 3) {
      errors.name = 'Название должно быть не менее 3 символов';
    }
    
    if (editForm.description && editForm.description.length > MAX_DESCRIPTION_LENGTH) {
      errors.description = `Описание не должно превышать ${MAX_DESCRIPTION_LENGTH} символов`;
    }
    
    return errors;
  };

  const handleSaveProject = async (e) => {
    e.preventDefault();
    
    const errors = validateForm();
    if (Object.keys(errors).length > 0) {
      setEditErrors(errors);
      return;
    }

    setLoading(true);
    try {
      await projectService.updateProject(project.id, {
        name: editForm.name.trim(),
        description: editForm.description.trim(),
        status: editForm.status
      });
      
      onProjectUpdated();
      setEditErrors({});
    
      alert('Проект успешно обновлен!');
      
    } catch (error) {
      console.error('Error updating project:', error);
      alert('Ошибка при обновлении проекта');
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteProject = async () => {
    if (confirmationText !== project.name) {
      setDeleteError(`Для подтверждения введите "${project.name}"`);
      return;
    }

    setDeleteLoading(true);
    try {
      await projectService.deleteProject(project.id);
      onProjectDeleted();
    } catch (error) {
      console.error('Error deleting project:', error);
      alert('Ошибка при удалении проекта');
    } finally {
      setDeleteLoading(false);
    }
  };

  const tabs = [
    { id: 'general', label: 'Основные'},
    { id: 'team', label: 'Команда'},
    { id: 'danger', label: 'Опасная зона'},
  ];

  return (
    <div className="bg-white rounded-lg shadow-sm p-6">
      <h2 className="text-xl font-semibold text-gray-800 mb-6">Настройки проекта</h2>
      
      {/* Навигация по вкладкам */}
      <div className="border-b border-gray-200 mb-6">
        <nav className="flex space-x-8">
          {tabs.map((tab) => (
            <button
              key={tab.id}
              onClick={() => setActiveTab(tab.id)}
              className={`py-2 px-1 border-b-2 font-medium text-sm flex items-center gap-2 ${
                activeTab === tab.id
                  ? 'border-blue-500 text-blue-600'
                  : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300'
              }`}
            >
              <span>{tab.icon}</span>
              {tab.label}
            </button>
          ))}
        </nav>
      </div>

      {/* Содержимое вкладок */}
      <div className="min-h-[200px]">
        {activeTab === 'general' && (
          <div className="space-y-6">
            <div>
              <h3 className="text-lg font-medium text-gray-800 mb-4">Основные настройки</h3>
              
              <form onSubmit={handleSaveProject} className="space-y-4">
                {/* Название проекта */}
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Название проекта *
                  </label>
                  <input
                    type="text"
                    name="name"
                    value={editForm.name}
                    onChange={handleEditChange}
                    className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 ${
                      editErrors.name ? 'border-red-300' : 'border-gray-300'
                    }`}
                    placeholder="Введите название проекта"
                  />
                  {editErrors.name && (
                    <p className="text-sm text-red-600 mt-1">{editErrors.name}</p>
                  )}
                </div>

                {/* Описание проекта */}
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Описание
                  </label>
                  <textarea
                    name="description"
                    value={editForm.description}
                    onChange={handleEditChange}
                    rows={3}
                    className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 ${
                      editErrors.description ? 'border-red-300' : 'border-gray-300'
                    }`}
                    placeholder="Опишите ваш проект..."
                  />
                  <div className="flex justify-between text-xs mt-1">
                    <span className={`${editForm.description.length > MAX_DESCRIPTION_LENGTH ? 'text-red-600' : 'text-gray-500'}`}>
                      {editForm.description.length}/{MAX_DESCRIPTION_LENGTH} символов
                    </span>
                    {editForm.description.length > MAX_DESCRIPTION_LENGTH && (
                      <span className="text-red-600">Превышен лимит!</span>
                    )}
                  </div>
                  {editErrors.description && (
                    <p className="text-sm text-red-600 mt-1">{editErrors.description}</p>
                  )}
                </div>

                {/* Статус проекта */}
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Статус проекта
                  </label>
                  <select
                    name="status"
                    value={editForm.status}
                    onChange={handleEditChange}
                    className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                  >
                    <option value="Active">Активен</option>
                    <option value="Completed">Завершен</option>
                    <option value="Inactive">На паузе</option>
                  </select>
                  <p className="text-xs text-gray-500 mt-1">
                    {editForm.status === 'Active' && 'Проект активен и виден команде'}
                    {editForm.status === 'Completed' && 'Проект завершен, задачи доступны только для просмотра'}
                    {editForm.status === 'Inactive' && 'Проект на паузе, скрыт из основных списков'}
                  </p>
                </div>

                {/* Кнопка сохранения */}
                <div className="pt-4 border-t border-gray-200">
                  <button
                    type="submit"
                    disabled={loading || editForm.description.length > MAX_DESCRIPTION_LENGTH}
                    className="px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed transition-colors flex items-center gap-2"
                  >
                    {loading ? (
                      <>
                        <div className="animate-spin rounded-full h-4 w-4 border-2 border-white border-t-transparent"></div>
                        Сохранение...
                      </>
                    ) : (
                      'Сохранить изменения'
                    )}
                  </button>
                </div>
              </form>
            </div>
          </div>
        )}

        {activeTab === 'team' && (
          <div className="space-y-4">
            <h3 className="text-lg font-medium text-gray-800">Управление командой</h3>
            <p className="text-gray-600 text-sm">
              Приглашайте участников и управляйте правами доступа.
            </p>
            <div className="bg-blue-50 border border-blue-200 rounded-md p-4">
              <div className="flex">
                <div className="ml-3">
                  <p className="text-sm text-blue-700">
                    Функциональность в разработке.
                  </p>
                </div>
              </div>
            </div>
          </div>
        )}

        {activeTab === 'danger' && (
          <div className="space-y-6">
            <h3 className="text-lg font-medium text-gray-800">Опасная зона</h3>
            
            {!showDeleteConfirm ? (
              // Кнопка для показа подтверждения
              <div className="bg-red-50 border border-red-200 rounded-md p-4">
                <div className="flex">
                  <div className="ml-3">
                    <h4 className="text-sm font-medium text-red-800">
                      Удаление проекта
                    </h4>
                    <p className="text-sm text-red-700 mt-1">
                      Это действие нельзя отменить. Проект и все связанные с ним задачи будут удалены навсегда.
                    </p>
                    
                    <button
                      onClick={() => setShowDeleteConfirm(true)}
                      className="mt-3 px-4 py-2 bg-red-600 text-white rounded-md hover:bg-red-700 transition-colors"
                    >
                      Удалить проект
                    </button>
                  </div>
                </div>
              </div>
            ) : (
              // Форма подтверждения удаления
              <div className="bg-red-50 border border-red-200 rounded-md p-6">
                <div className="flex">
                  <div className="ml-4">
                    <h4 className="text-lg font-medium text-red-800 mb-2">
                      Вы уверены, что хотите удалить этот проект?
                    </h4>
                    
                    <p className="text-sm text-red-700 mb-4">
                      Это действие <strong>нельзя отменить</strong>. Будет удален проект <strong>"{project.name}"</strong> и все связанные с ним задачи.
                    </p>

                    <div className="space-y-3">
                      <p className="text-sm text-red-800 font-medium">
                        Для подтверждения введите название проекта:
                      </p>
                      
                      <input
                        type="text"
                        value={confirmationText}
                        onChange={(e) => {
                          setConfirmationText(e.target.value);
                          setDeleteError('');
                        }}
                        placeholder={`Введите "${project.name}" для подтверждения`}
                        className="w-full px-3 py-2 border border-red-300 rounded-md focus:outline-none focus:ring-2 focus:ring-red-500 focus:border-red-500"
                        autoFocus
                      />

                      {deleteError && (
                        <p className="text-sm text-red-600">{deleteError}</p>
                      )}

                      <div className="flex space-x-3 pt-2">
                        <button
                          onClick={() => {
                            setShowDeleteConfirm(false);
                            setConfirmationText('');
                            setDeleteError('');
                          }}
                          className="px-4 py-2 text-gray-600 border border-gray-300 rounded-md hover:bg-gray-50 transition-colors"
                        >
                          Отмена
                        </button>
                        <button
                          onClick={handleDeleteProject}
                          disabled={deleteLoading || confirmationText !== project.name}
                          className="px-4 py-2 bg-red-600 text-white rounded-md hover:bg-red-700 disabled:opacity-50 disabled:cursor-not-allowed transition-colors flex items-center gap-2"
                        >
                          {deleteLoading ? (
                            <>
                              <div className="animate-spin rounded-full h-4 w-4 border-2 border-white border-t-transparent"></div>
                              Удаление...
                            </>
                          ) : (
                            'Да, удалить проект'
                          )}
                        </button>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
};

export default ProjectSettingsPanel;