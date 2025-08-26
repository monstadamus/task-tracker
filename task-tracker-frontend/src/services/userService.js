import api from './api';

export const userService = {
  async getUserStats(userId) {
    try {
      const response = await api.get('/Projects/stats');
      return response.data;
    } catch (error) {
      console.error('Error fetching user stats:', error);
      // Возвращаем заглушку в случае ошибки
      return {
        totalProjects: 0,
        activeProjects: 0,
        completedProjects: 0,
        inactiveProjects: 0
      };
    }
  },

  async updateUserProfile(userId, userData) {
    try {
      console.log('Updating user:', userId, userData);
      return userData;
    } catch (error) {
      console.error('Error updating user profile:', error);
      throw error;
    }
  }
};