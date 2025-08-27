import { useState, useEffect } from "react";
import { useParams, Link } from "react-router-dom";
import Sidebar from "../components/Layout/Sidebar";
import Header from "../components/Layout/Header";
import KanbanBoard from "../components/Projects/KanbanBoard";
import ProjectSettingsPanel from "../components/Projects/ProjectSettingsPanel";
import { projectService } from "../services/projectService";
import { objectiveService } from "../services/objectiveService";

const ProjectPage = ({ isSidebarCollapsed, setIsSidebarCollapsed }) => {
  const { projectId } = useParams();
  const [project, setProject] = useState(null);
  const [objectives, setObjectives] = useState([]);
  const [stats, setStats] = useState({
    totalObjectives: 0,
    todo: 0,
    inProgress: 0,
    done: 0,
  });
  const [loading, setLoading] = useState(true);
  const [showSettings, setShowSettings] = useState(false);

  useEffect(() => {
    if (projectId) {
      loadProjectData();
    }
  }, [projectId]);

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

  const loadProjectData = async () => {
    try {
      setLoading(true);
      
      // Загружаем проект
      const projectData = await projectService.getProjectById(projectId);
      
      // Загружаем задачи проекта
      const objectivesData = await objectiveService.getProjectObjectives(projectId);

      setProject(projectData);
      setObjectives(objectivesData);
      calculateStats(objectivesData);
    } catch (error) {
      console.error("Error loading project data:", error);
      alert("Ошибка при загрузке проекта");
    } finally {
      setLoading(false);
    }
  };

  const calculateStats = (objectives) => {
    const todo = objectives.filter(
      (o) => o.status === 0 || o.status === "ToDo"
    ).length;
    const inProgress = objectives.filter(
      (o) => o.status === 1 || o.status === "InProgress"
    ).length;
    const done = objectives.filter(
      (o) => o.status === 2 || o.status === "Done"
    ).length;

    setStats({
      totalObjectives: objectives.length,
      todo,
      inProgress,
      done,
    });
  };

  const handleObjectiveUpdate = () => {
    loadProjectData(); // Перезагружаем данные при изменении задач
  };

  const handleProjectUpdated = () => {
    loadProjectData(); // Перезагружаем данные при изменении проекта
    setShowSettings(false);
  };

  const handleProjectDeleted = () => {
    window.location.href = "/projects";
  };

  if (loading) {
    return (
      <div className="flex h-screen bg-gray-100">
        <Sidebar
          isCollapsed={isSidebarCollapsed}
          onToggle={() => setIsSidebarCollapsed(!isSidebarCollapsed)}
        />
        <div className="flex-1 flex items-center justify-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
        </div>
      </div>
    );
  }

  if (!project) {
    return (
      <div className="flex h-screen bg-gray-100">
        <Sidebar
          isCollapsed={isSidebarCollapsed}
          onToggle={() => setIsSidebarCollapsed(!isSidebarCollapsed)}
        />
        <div className="flex-1 flex items-center justify-center">
          <div className="text-center">
            <h2 className="text-2xl font-bold text-gray-800 mb-4">
              Проект не найден
            </h2>
            <Link to="/projects" className="text-blue-600 hover:text-blue-800">
              Вернуться к списку проектов
            </Link>
          </div>
        </div>
      </div>
    );
  }

  const projectStatus = project.status || project.Status || "Active";
  const statusConfig = getStatusConfig(projectStatus);

  return (
    <div className="flex h-screen bg-gray-100">
      <Sidebar
        isCollapsed={isSidebarCollapsed}
        onToggle={() => setIsSidebarCollapsed(!isSidebarCollapsed)}
      />

      <div className="flex-1 flex flex-col">
        <Header mode="project" lastUpdated={project?.updatedAt} />

        <main className="flex-1 p-6 overflow-auto">
          {/* Хлебные крошки */}
          <nav className="mb-6">
            <Link
              to="/projects"
              className="px-4 py-2 bg-gray-200 text-black rounded-md hover:bg-gray-300 text-sm justify-between gap-2"
            >
              Назад к проектам
            </Link>
          </nav>

          {/* Заголовок и статистика */}
          <div className="bg-white rounded-lg shadow-sm p-6 mb-6">
            <div className="flex items-center justify-between mb-4">
              <div className="flex-1">
                <h1 className="text-2xl font-bold text-gray-800 mb-2">
                  {project?.name}
                </h1>
                {project?.description && (
                  <p className="text-gray-600 line-clamp-2">
                    {project?.description}
                  </p>
                )}
              </div>

              <div className="flex flex-col items-end space-y-3">
                {/* Статус проекта */}
                <div
                  className={`flex items-center gap-2 px-3 py-1 rounded-full ${statusConfig.bg} w-fit`}
                >
                  <span className={`text-xs font-medium ${statusConfig.color}`}>
                    {statusConfig.text}
                  </span>
                </div>

                {/* Кнопка настроек */}
                <button
                  onClick={() => setShowSettings(!showSettings)}
                  className="px-4 py-2 bg-gray-100 text-black rounded-md hover:bg-gray-200 text-sm flex items-center gap-2"
                >
                  Настройки
                </button>
              </div>
            </div>

            {/* Статистика задач */}
            <div className="grid grid-cols-4 gap-4 pt-4 border-t border-gray-200">
              <div className="text-center">
                <div className="text-2xl font-bold text-gray-800">
                  {stats.totalObjectives}
                </div>
                <div className="text-sm text-gray-500">Всего задач</div>
              </div>
              <div className="text-center">
                <div className="text-2xl font-bold text-orange-600">
                  {stats.todo}
                </div>
                <div className="text-sm text-gray-500">К выполнению</div>
              </div>
              <div className="text-center">
                <div className="text-2xl font-bold text-blue-600">
                  {stats.inProgress}
                </div>
                <div className="text-sm text-gray-500">В процессе</div>
              </div>
              <div className="text-center">
                <div className="text-2xl font-bold text-green-600">
                  {stats.done}
                </div>
                <div className="text-sm text-gray-500">Выполнено</div>
              </div>
            </div>
          </div>

          {/* Панель настроек проекта */}
          {showSettings && (
            <div className="mb-6">
              <ProjectSettingsPanel
                project={project}
                onProjectUpdated={handleProjectUpdated}
                onProjectDeleted={handleProjectDeleted}
              />
            </div>
          )}

          {/* Канбан доска */}
          {!showSettings && (
            <KanbanBoard
              objectives={objectives}
              projectId={projectId}
              onObjectiveUpdate={handleObjectiveUpdate}
            />
          )}
        </main>
      </div>
    </div>
  );
};

export default ProjectPage;