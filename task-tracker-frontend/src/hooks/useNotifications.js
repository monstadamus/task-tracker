import { useState, useEffect } from 'react';
import { notificationService } from '../services/notificationService';

export const useNotifications = (pollInterval = 30000) => {
  const [unreadCount, setUnreadCount] = useState(0);

  useEffect(() => {
    const loadUnreadCount = async () => {
      try {
        const count = await notificationService.getUnreadCount();
        setUnreadCount(count);
      } catch (error) {
        console.error('Error loading unread count:', error);
      }
    };

    loadUnreadCount();

    const interval = setInterval(loadUnreadCount, pollInterval);
    return () => clearInterval(interval);
  }, [pollInterval]);

  return { unreadCount };
};