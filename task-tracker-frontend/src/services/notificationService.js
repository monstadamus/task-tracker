import api from "./api";

export const notificationService = {
  async getNotifications(unreadOnly = false) {
    try {
      const params = unreadOnly ? { unreadOnly: true } : {};
      const response = await api.get("/notifications", { params });
      return response.data.notifications || [];
    } catch (error) {
      console.error("Error fetching notifications:", error);
      return [];
    }
  },

  async getUnreadCount() {
    try {
      const response = await api.get("/notifications/unread/count");
      return response.data.count || 0;
    } catch (error) {
      console.error("Error fetching unread count:", error);
      return 0;
    }
  },

  async markAsRead(notificationId) {
    try {
      await api.post(`/notifications/${notificationId}/read`);
      return true;
    } catch (error) {
      console.error("Error marking notification as read:", error);
      return false;
    }
  },

  async markAllAsRead() {
    try {
      await api.post("/notifications/read-all");
      return true;
    } catch (error) {
      console.error("Error marking all notifications as read:", error);
      return false;
    }
  },

  async deleteNotification(notificationId) {
    try {
      await api.delete(`/notifications/${notificationId}`);
      return true;
    } catch (error) {
      console.error("Error deleting notification:", error);
      return false;
    }
  }
};