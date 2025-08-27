import api from "./api";

const normalizeRole = (role) => {
  if (typeof role === 'number') {
    // Преобразуем числовые значения в строковые
    const roleMap = {
      0: 'Viewer',
      1: 'Contributor', 
      2: 'Admin',
      3: 'Owner'
    };
    return roleMap[role] || role;
  }
  return role;
};

export const projectMemberService = {
  // Получить всех участников проекта
  async getProjectMembers(projectId) {
  try {
    const response = await api.get(`/projects/${projectId}/members`);
    // Нормализуем роли для всех участников
    const members = response.data.map(member => ({
      ...member,
      role: normalizeRole(member.role) // ДОБАВЬТЕ normalizeRole ЗДЕСЬ!
    }));
    console.log('Normalized members:', members);
    return members;
  } catch (error) {
    console.error('Error in getProjectMembers:', error);
    throw error;
  }
},

  // Поиск участников
  async searchMembers(projectId, query) {
    const response = await api.get(`/projects/${projectId}/members/search`, {
      params: { query },
    });
    return response.data;
  },

  // Пригласить пользователя по email
  async inviteUser(projectId, userEmail, role) {
    await api.post(`/projects/${projectId}/members/invite`, {
      userEmail,
      role,
    });
  },

  // Добавить участника
  async addMember(projectId, userId, role) {
    const response = await api.post(`/projects/${projectId}/members`, {
      userId,
      role,
    });
    return response.data;
  },

  // Изменить роль участника
  async updateMemberRole(projectId, memberId, role) {
    const response = await api.put(
      `/projects/${projectId}/members/${memberId}`,
      {
        role,
      }
    );
    return response.data;
  },

  // Удалить участника
  async removeMember(projectId, memberId) {
    await api.delete(`/projects/${projectId}/members/${memberId}`);
  },

  // Покинуть проект
  async leaveProject(projectId) {
    await api.delete(`/projects/${projectId}/members/me`);
  },

  // Получить информацию о текущем пользователе в проекте
  async getCurrentMemberInfo(projectId) {
    try {
      console.log("Fetching current member info for project:", projectId);
      const response = await api.get(`/projects/${projectId}/members/me`);
      console.log("Current member response:", response.data);

      const data = response.data;
      return {
        id: data.id || data.Id,
        userId: data.userId || data.UserId,
        role: normalizeRole(data.role || data.Role), // ДОБАВЬТЕ normalizeRole ЗДЕСЬ!
        userName: data.userName || data.UserName,
        userEmail: data.userEmail || data.UserEmail,
      };
    } catch (error) {
      console.error("Error in getCurrentMemberInfo:", error);
      // Возвращаем mock данные для тестирования
      return {
        id: "mock-id",
        userId: "user-mock-id",
        role: PROJECT_ROLES.OWNER,
        userName: "Current User",
        userEmail: "user@example.com",
      };
    }
  },

  // Проверить роль пользователя
  async checkUserRole(projectId, userId, role) {
    const response = await api.get(
      `/projects/${projectId}/members/check-role`,
      {
        params: { userId, role },
      }
    );
    return response.data.hasPermission;
  },
};

// Константы ролей для удобства
export const PROJECT_ROLES = {
  VIEWER: "Viewer",
  CONTRIBUTOR: "Contributor",
  ADMIN: "Admin",
  OWNER: "Owner",
};

export const PROJECT_ROLES_DISPLAY = {
  Viewer: "Наблюдатель",
  Contributor: "Участник",
  Admin: "Администратор",
  Owner: "Владелец",
};
