export const getStatusConfig = (status) => {
  switch (status) {
    case 'Active': return { text: 'Активен', color: 'text-green-600', bg: 'bg-green-50' };
    case 'Completed': return { text: 'Завершен', color: 'text-blue-600', bg: 'bg-blue-50' };
    case 'Inactive': return { text: 'На паузе', color: 'text-yellow-600', bg: 'bg-yellow-50' };
    default: return { text: status, color: 'text-gray-600', bg: 'bg-gray-50' };
  }
};