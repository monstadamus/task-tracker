import { useState, useEffect } from "react";
import {
  projectMemberService,
  PROJECT_ROLES,
  PROJECT_ROLES_DISPLAY,
} from "../../services/projectMemberService";
import { useAuth } from "../../contexts/AuthContext";

const ProjectMembersManagement = ({ project }) => {
  const [members, setMembers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [searchTerm, setSearchTerm] = useState("");
  const [inviteEmail, setInviteEmail] = useState("");
  const [inviteRole, setInviteRole] = useState(PROJECT_ROLES.CONTRIBUTOR);
  const [inviteLoading, setInviteLoading] = useState(false);
  const [currentUserRole, setCurrentUserRole] = useState(null);
  const [currentUserMemberId, setCurrentUserMemberId] = useState(null);
  const { user } = useAuth();

  useEffect(() => {
    if (project) {
      loadMembers();
      loadCurrentUserRole();
    }
  }, [project]);

  const loadMembers = async () => {
    try {
      setLoading(true);
      const data = await projectMemberService.getProjectMembers(project.id);
      setMembers(data);
    } catch (error) {
      console.error("Error loading members:", error);
      alert("Ошибка при загрузке участников");
    } finally {
      setLoading(false);
    }
  };

  const loadCurrentUserRole = async () => {
    try {
      console.log("Loading current user role for project:", project.id);
      const memberInfo = await projectMemberService.getCurrentMemberInfo(
        project.id
      );
      console.log("Current member API response:", memberInfo);

      // Проверьте структуру ответа - возможно роль в другом поле
      if (memberInfo) {
        const role =
          memberInfo.role || memberInfo.Role || memberInfo.projectRole;
        if (role) {
          setCurrentUserRole(role);
          setCurrentUserMemberId(memberInfo.id || memberInfo.Id);
          console.log("Set current role to:", role);
        } else {
          console.error("Role not found in response:", memberInfo);
        }
      }
    } catch (error) {
      console.error("Error loading current user role:", error);
      // Временно установите роль для тестирования
      setCurrentUserRole(PROJECT_ROLES.OWNER);
    }
  };

  const handleInvite = async (e) => {
    e.preventDefault();
    if (!inviteEmail.trim()) return;

    try {
      setInviteLoading(true);
      await projectMemberService.inviteUser(
        project.id,
        inviteEmail.trim(),
        inviteRole
      );
      setInviteEmail("");
      alert("Приглашение отправлено!");
      loadMembers(); // Обновляем список
    } catch (error) {
      console.error("Error inviting user:", error);
      const errorMessage =
        error.response?.data?.message ||
        error.response?.data?.error ||
        "Ошибка при отправке приглашения";
      alert(errorMessage);
    } finally {
      setInviteLoading(false);
    }
  };

  const handleRoleChange = async (memberId, newRole) => {
    try {
      await projectMemberService.updateMemberRole(
        project.id,
        memberId,
        newRole
      );
      alert("Роль обновлена!");
      loadMembers(); // Обновляем список
    } catch (error) {
      console.error("Error updating role:", error);
      const errorMessage =
        error.response?.data?.message ||
        error.response?.data?.error ||
        "Ошибка при обновлении роли";
      alert(errorMessage);
    }
  };

  const handleRemoveMember = async (memberId, userName) => {
    if (!confirm(`Вы уверены, что хотите удалить ${userName} из проекта?`))
      return;

    try {
      await projectMemberService.removeMember(project.id, memberId);
      alert("Участник удален!");
      loadMembers(); // Обновляем список
    } catch (error) {
      console.error("Error removing member:", error);
      const errorMessage =
        error.response?.data?.message ||
        error.response?.data?.error ||
        "Ошибка при удалении участника";
      alert(errorMessage);
    }
  };

  const handleLeaveProject = async () => {
    if (!confirm("Вы уверены, что хотите покинуть проект?")) return;

    try {
      await projectMemberService.leaveProject(project.id);
      alert("Вы покинули проект");
      // Перенаправляем на страницу проектов
      window.location.href = "/projects";
    } catch (error) {
      console.error("Error leaving project:", error);
      const errorMessage =
        error.response?.data?.message ||
        error.response?.data?.error ||
        "Ошибка при выходе из проекта";
      alert(errorMessage);
    }
  };

  // Проверка прав для управления участниками
  const canManageMembers = () => {
    return (
      currentUserRole === PROJECT_ROLES.ADMIN ||
      currentUserRole === PROJECT_ROLES.OWNER
    );
  };

  // Проверка прав для изменения ролей (только владелец может менять роли)
  const canChangeRoles = () => {
    return currentUserRole === PROJECT_ROLES.OWNER;
  };

  // Проверка, является ли пользователь владельцем
  const isOwner = () => {
    return currentUserRole === PROJECT_ROLES.OWNER;
  };

  // Проверка, можно ли удалить участника
  const canRemoveMember = (member) => {
    // Нельзя удалить себя через эту кнопку (для этого есть кнопка "Покинуть проект")
    if (member.userId === user.userId) return false;

    // Владелец может удалить любого
    if (isOwner()) return true;

    // Админ может удалить только участников и наблюдателей
    if (currentUserRole === PROJECT_ROLES.ADMIN) {
      return (
        member.role === PROJECT_ROLES.VIEWER ||
        member.role === PROJECT_ROLES.CONTRIBUTOR
      );
    }

    return false;
  };

  const filteredMembers = members.filter(
    (member) =>
      member.userName?.toLowerCase().includes(searchTerm.toLowerCase()) ||
      member.userEmail?.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div className="space-y-6">
      <div>
        <h3 className="text-lg font-medium text-gray-800 mb-4">
          Управление участниками
        </h3>
        <p className="text-gray-600 text-sm mb-4">
          Приглашайте участников и управляйте правами доступа к проекту.
          {currentUserRole &&
            ` Ваша роль: ${PROJECT_ROLES_DISPLAY[currentUserRole]}`}
        </p>
      </div>

      {/* Форма приглашения */}
      {canManageMembers() && (
        <div className="bg-white p-4 rounded-lg border border-gray-200">
          <h4 className="font-semibold text-black mb-3">
            Пригласить участника
          </h4>
          <form
            onSubmit={handleInvite}
            className="flex gap-3 flex-col sm:flex-row"
          >
            <input
              type="email"
              placeholder="Email пользователя"
              value={inviteEmail}
              onChange={(e) => setInviteEmail(e.target.value)}
              className="flex-1 px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              required
            />
            <select
              value={inviteRole}
              onChange={(e) => setInviteRole(e.target.value)}
              className="px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
            >
              <option value={PROJECT_ROLES.VIEWER}>Наблюдатель</option>
              <option value={PROJECT_ROLES.CONTRIBUTOR}>Участник</option>
              {isOwner() && (
                <option value={PROJECT_ROLES.ADMIN}>Администратор</option>
              )}
            </select>
            <button
              type="submit"
              disabled={inviteLoading}
              className="px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:opacity-50 whitespace-nowrap"
            >
              {inviteLoading ? "Отправка..." : "Пригласить"}
            </button>
          </form>
        </div>
      )}

      {/* Поиск */}
      <div>
        <input
          type="text"
          placeholder="Поиск участников..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
        />
      </div>

      {/* Список участников */}
      <div className="space-y-3">
        {loading ? (
          <div className="text-center py-8">
            <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600 mx-auto"></div>
          </div>
        ) : filteredMembers.length === 0 ? (
          <div className="text-center py-8 text-gray-500">
            {searchTerm ? "Участники не найдены" : "В проекте нет участников"}
          </div>
        ) : (
          filteredMembers.map((member) => (
            <div
              key={member.id}
              className="flex items-center justify-between p-4 bg-gray-50 rounded-lg border border-gray-200"
            >
              <div className="flex items-center space-x-3 flex-1 min-w-0">
                <div className="w-10 h-10 bg-blue-500 rounded-full flex items-center justify-center text-white font-semibold flex-shrink-0">
                  {member.userName?.charAt(0)?.toUpperCase() || "U"}
                </div>
                <div className="min-w-0 flex-1">
                  <div className="font-semibold text-gray-800 truncate">
                    {member.userName || "Неизвестный пользователь"}
                    {member.userId === user.userId && " (Вы)"}
                  </div>
                  <div className="text-sm text-gray-600 truncate">
                    {member.userEmail}
                  </div>
                </div>
              </div>

              <div className="flex items-center space-x-3 flex-shrink-0 ml-3">
                {/* Роль */}
                {canChangeRoles() && member.userId !== user.userId ? (
                  <select
                    value={member.role}
                    onChange={(e) =>
                      handleRoleChange(member.id, e.target.value)
                    }
                    className="px-2 py-1 border border-gray-300 rounded text-sm"
                  >
                    <option value={PROJECT_ROLES.VIEWER}>Наблюдатель</option>
                    <option value={PROJECT_ROLES.CONTRIBUTOR}>Участник</option>
                    <option value={PROJECT_ROLES.ADMIN}>Администратор</option>
                    {member.role !== PROJECT_ROLES.OWNER && (
                      <option value={PROJECT_ROLES.OWNER}>Владелец</option>
                    )}
                  </select>
                ) : (
                  <span className="px-2 py-1 bg-gray-200 rounded text-sm whitespace-nowrap">
                    {PROJECT_ROLES_DISPLAY[member.role] || member.role}
                  </span>
                )}

                {/* Кнопки действий */}
                {canRemoveMember(member) && (
                  <button
                    onClick={() =>
                      handleRemoveMember(member.id, member.userName)
                    }
                    className="px-2 py-1 bg-red-100 text-red-600 rounded text-sm hover:bg-red-200 whitespace-nowrap"
                  >
                    Удалить
                  </button>
                )}
              </div>
            </div>
          ))
        )}
      </div>

      {/* Кнопка выхода из проекта (только если не владелец) */}
      {currentUserRole && currentUserRole !== PROJECT_ROLES.OWNER && (
        <div className="pt-4 border-t border-gray-200">
          <button
            onClick={handleLeaveProject}
            className="px-4 py-2 bg-red-600 text-white rounded-md hover:bg-red-700"
          >
            Покинуть проект
          </button>
        </div>
      )}

      {/* Предупреждение для владельца */}
      {currentUserRole === PROJECT_ROLES.OWNER && (
        <div className="pt-4 border-t border-gray-200">
          <p className="text-sm text-gray-600 mb-2">
            Вы являетесь владельцем проекта. Чтобы передать права владения,
            назначьте другого участника владельцем, а затем покиньте проект.
          </p>
        </div>
      )}
    </div>
  );
};

export default ProjectMembersManagement;
