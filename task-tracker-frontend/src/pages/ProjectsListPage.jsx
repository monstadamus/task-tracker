// src/pages/Home.jsx
import { useState, useEffect } from "react";
import Sidebar from "../components/Layout/Sidebar";
import Header from "../components/Layout/Header";
import ProjectCard from "../components/Projects/ProjectCard";
import ProjectList from "../components/Projects/ProjectList";
import FilterPanel from "../components/Projects/FilterPanel";
import CreateProjectModal from "../components/Projects/CreateProjectModal";
import { projectService } from "../services/projectService";

const ProjectsListPage = () => {
  const [projects, setProjects] = useState([]);
  const [stats, setStats] = useState({
    totalProjects: 0,
    activeProjects: 0,
    completedProjects: 0,
    inactiveProjects: 0,
  });
  const [filters, setFilters] = useState({
    status: null,
    sortBy: "createdAt",
    sortDescending: true,
    gridView: true,
    search: "",
  });
  const [loading, setLoading] = useState(true);
  const [isModalOpen, setIsModalOpen] = useState(false);

  useEffect(() => {
  const handleOpenCreateModal = () => {
    setIsModalOpen(true);
  };

  window.addEventListener('openCreateProjectModal', handleOpenCreateModal);
  
  return () => {
    window.removeEventListener('openCreateProjectModal', handleOpenCreateModal);
  };
}, []);

  useEffect(() => {
    loadStats();
    loadProjects();
  }, [filters]);


  const loadStats = async () => {
    try {
      const statsData = await projectService.getProjectStats();
      setStats(statsData);
    } catch (error) {
      console.error("Error loading stats:", error);
    }
  };

  const loadProjects = async () => {
    try {
      setLoading(true);
      const params = {
        search: filters.search,
        status: filters.status,
        sortBy: filters.sortBy,
        sortDescending: filters.sortDescending,
      };

      const response = await projectService.getProjects(params);
      setProjects(response.projects || []);
    } catch (error) {
      console.error("Error loading projects:", error);
    } finally {
      setLoading(false);
    }
  };

  const handleFilterChange = (status) => {
    setFilters((prev) => ({ ...prev, status }));
  };

  const handleSortChange = (sortBy, sortDescending) => {
    setFilters((prev) => ({ ...prev, sortBy, sortDescending }));
  };

  const handleViewChange = (gridView) => {
    setFilters((prev) => ({ ...prev, gridView }));
  };

  const handleSearch = (search) => {
    setFilters((prev) => ({ ...prev, search }));
  };

  const handleCreateProject = async (projectData) => {
    try {
      const newProject = await projectService.createProject(projectData);
      setProjects((prev) => [newProject, ...prev]);
      loadStats();
    } catch (error) {
      console.error("Error creating project:", error);
      throw error;
    }
  };

  return (
    <div className="flex h-screen bg-gray-100">
      <Sidebar />

      <div className="flex-1 flex flex-col">
        <Header
          mode="projects"
          stats={{
            totalProjects: projects.length,
            activeProjects: projects.filter((p) => p.status === "Active")
              .length,
          }}
          onCreateProject={handleCreateProject}
        />

        <main className="flex-1 p-6 overflow-auto">
          <FilterPanel
            filters={filters}
            onFilterChange={handleFilterChange}
            onSortChange={handleSortChange}
            onViewChange={handleViewChange}
            onSearch={handleSearch}
            onCreateProject={() => setIsModalOpen(true)}
          />

          {loading ? (
            <div className="flex justify-center items-center h-64">
              <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
            </div>
          ) : projects.length === 0 ? (
            <div className="text-center py-12">
              <div className="text-6xl mb-4">📋</div>
              <h3 className="text-xl font-semibold text-gray-600 mb-2">
                {filters.status || filters.search
                  ? "Проекты не найдены"
                  : "Нет проектов"}
              </h3>
              <p className="text-gray-500 mb-4">
                {filters.status || filters.search
                  ? "Попробуйте изменить условия поиска или фильтры"
                  : "Создайте свой первый проект чтобы начать работу"}
              </p>
              {!filters.status && !filters.search && (
                <button
                  onClick={() => setIsModalOpen(true)}
                  className="bg-blue-600 hover:bg-blue-700 text-white px-6 py-2 rounded-lg"
                >
                  Создать проект
                </button>
              )}
            </div>
          ) : filters.gridView ? (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4">
              {projects.map((project) => (
                <ProjectCard key={project.id} project={project} />
              ))}
            </div>
          ) : (
            <div className="space-y-2">
              {projects.map((project) => (
                <ProjectList key={project.id} project={project} />
              ))}
            </div>
          )}
        </main>
      </div>

      <CreateProjectModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        onCreate={handleCreateProject}
      />
    </div>
  );
};

export default ProjectsListPage;
