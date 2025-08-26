import { Link } from "react-router-dom";

const ProjectCard = ({ project }) => {
  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleDateString("ru-RU", {
      day: "numeric",
      month: "short",
      year: "numeric",
    });
  };

  const getStatusConfig = (status) => {
    switch (status) {
      case "Active":
        return { text: "Активен", color: "text-green-600", bg: "bg-green-50" };
      case "Completed":
        return { text: "Завершен", color: "text-blue-600", bg: "bg-blue-50" };
      case "Inactive":
        return {
          text: "На паузе",
          color: "text-yellow-600",
          bg: "bg-yellow-50",
        };
      default:
        return { text: status, color: "text-gray-600", bg: "bg-gray-50" };
    }
  };

  const projectStatus = project.status || project.Status || "Active";
  const statusConfig = getStatusConfig(projectStatus);
  const objectivesCount =
    project.objectivesCount || project.objectives?.length || 0;

  return (
    <Link to={`/project/${project.id}`} className="block">
      <div className="bg-white rounded-lg border border-gray-200 p-4 hover:shadow-md min-h-[220px] flex flex-col hover:border-blue-500 hover:border-2">
        {/* Заголовок и статус в одной строке */}
        <div className="flex items-center justify-between mb-3">
          {/* Название проекта */}
          <h3 className="text-lg font-bold text-gray-900">{project.name}</h3>

          {/* Статус */}
          <div
            className={`flex items-center gap-2 px-3 py-1 rounded-full ${statusConfig.bg}`}
          >
            <span className={`text-xs font-medium ${statusConfig.color}`}>
              {statusConfig.text}
            </span>
          </div>
        </div>

        {/* Описание */}
        {project.description && (
          <p className="text-gray-600 text-sm mb-4 line-clamp-2 truncate">
            {project.description}
          </p>
        )}

        {/* Разделитель */}
        <div className="border-t border-gray-200 mb-3"></div>

        {/* Футер */}
        <div className="flex justify-between items-center">
          <div className="text-center">
            <div className="text-xl font-bold text-gray-800">
              {objectivesCount}
            </div>
            <div className="text-xs text-gray-500">задач</div>
          </div>

          <div className="text-right">
            <div className="text-xs text-gray-500">Создан</div>
            <div className="text-sm font-medium text-gray-700">
              {formatDate(project.createdAt || project.CreatedAt)}
            </div>
          </div>
        </div>
      </div>
    </Link>
  );
};

export default ProjectCard;
