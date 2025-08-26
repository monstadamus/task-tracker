import { Link } from 'react-router-dom';

const ProjectList = ({ project }) => {
  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleDateString('ru-RU');
  };

  const getStatusConfig = (status) => {
    switch (status) {
      case 'Active': return { text: 'Активен', color: 'text-green-600', bg: 'bg-green-50' };
      case 'Completed': return { text: 'Завершен', color: 'text-blue-600', bg: 'bg-blue-50' };
      case 'Inactive': return { text: 'На паузе', color: 'text-yellow-600', bg: 'bg-yellow-50' };
      default: return { text: status, color: 'text-gray-600', bg: 'bg-gray-50' };
    }
  };

  const projectStatus = project.status || project.Status || 'Active';
  const statusConfig = getStatusConfig(projectStatus);
  const objectivesCount = project.objectivesCount || project.objectives?.length || 0;

  return (
    <Link to={`/project/${project.id}`} className="block">
      <div className="bg-white rounded-lg border border-gray-200 p-4 hover:shadow-md transition-shadow hover:border-blue-500 hover:border-2 w-308">
        <div className="flex items-center justify-between gap-4">
          {/* Левая часть - статус и контент */}
          <div className="flex items-center gap-3 flex-1 min-w-0">
            {/* Статус */}
            <div className={`flex items-center gap-2 px-3 py-1 rounded-full ${statusConfig.bg} flex-shrink-0`}>
              <span className={`text-xs font-medium ${statusConfig.color}`}>
                {statusConfig.text}
              </span>
            </div>
            
            {/* Название и описание */}
            <div className="flex-1 min-w-0">
              <h3 className="text-sm font-semibold text-gray-900 truncate">
                {project.name}
              </h3>
              {project.description && (
                <p className="text-gray-600 text-xs truncate mt-1 w-150">
                  {project.description}
                </p>
              )}
            </div>
          </div>
          
          {/* Правая часть - задачи и дата */}
          <div className="flex items-center gap-4 flex-shrink-0">
            <div className="text-center min-w-[50px]">
              <div className="text-xl font-bold text-gray-800">{objectivesCount}</div>
              <div className="text-[10px] text-gray-500">задач</div>
            </div>
            
            <div className="text-right min-w-[80px]">
              <div className="text-xs text-gray-500">
                {formatDate(project.createdAt)}
              </div>
            </div>
          </div>
        </div>
      </div>
    </Link>
  );
};

export default ProjectList;