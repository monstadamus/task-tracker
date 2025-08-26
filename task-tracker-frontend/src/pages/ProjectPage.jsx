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
    loadProjectData();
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
      const allProjectsResponse = await projectService.getProjects();
      const projectData = allProjectsResponse.projects.find(
        (p) => p.id === projectId
      );

      if (!projectData) {
        throw new Error("Project not found");
      }

      const objectivesData = await objectiveService.getProjectObjectives(
        projectId
      );

      setProject(projectData);
      setObjectives(objectivesData);
      calculateStats(objectivesData);
    } catch (error) {
      console.error("Error loading project data:", error);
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
        {/* Передаем дату обновления в Header */}
        <Header mode="project" lastUpdated={project?.updatedAt} />

        <main className="flex-1 p-6 overflow-auto">
          {/* Хлебные крошки */}
          <nav className="mb-6 w-full">
            <div className="bg-gray-200 rounded-lg hover:bg-gray-300 w-20">
              <Link
                to="/projects"
                className="py-2 text-gray-600 hover:text-blue-600 text-sm font-medium block text-center cursor-default"
              >
                Назад
              </Link>
            </div>
          </nav>

          {/* Заголовок и статистика */}
          <div className="bg-white rounded-lg shadow-sm p-6 mb-6">
            <div className="flex items-center justify-between mb-4">
              <div>
                <h1 className="text-2xl font-bold text-gray-800 mb-2">
                  {project?.name}
                </h1>
                <p className="text-gray-600 line-clamp-3 w-200">
                  {project?.description}
                </p>
              </div>

              <div className="text-right">
                {/* Статус проекта */}
                <div
                  className={`flex items-center gap-2 px-3 py-1 rounded-full ${statusConfig.bg} w-fit mb-3 ml-auto`}
                >
                  <span className={`text-xs font-medium ${statusConfig.color}`}>
                    {statusConfig.text}
                  </span>
                </div>

                {/* Только кнопка настроек - дата теперь в хедере */}
                <div className="bg-gray-100 p-1 rounded-lg hover:bg-gray-200">
                  <button
                    onClick={() => setShowSettings(!showSettings)}
                    className="py-1 text-gray-600 hover: text-sm font-medium flex items-center"
                  >
                    {showSettings ? "Скрыть настройки" : "Настройки проекта"}
                  </button>
                </div>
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
                <div className="text-2xl font-bold text-black">
                  {stats.todo}
                </div>
                <div className="text-sm text-gray-500">К выполнению</div>
              </div>
              <div className="text-center">
                <div className="text-2xl font-bold text-black">
                  {stats.inProgress}
                </div>
                <div className="text-sm text-">В процессе</div>
              </div>
              <div className="text-center">
                <div className="text-2xl font-bold text-black">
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
                onProjectUpdated={() => {
                  loadProjectData();
                  setShowSettings(false);
                }}
                onProjectDeleted={() => {
                  window.location.href = "/projects";
                }}
              />
            </div>
          )}

          {/* Канбан доска */}
          <KanbanBoard
            objectives={objectives}
            projectId={projectId}
            onObjectiveUpdate={loadProjectData}
          />
        </main>
      </div>
    </div>
  );
};

export default ProjectPage;