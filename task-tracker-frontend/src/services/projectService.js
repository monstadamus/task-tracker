import api from "./api";

export const projectService = {
  async getProjects(params = {}) {
    try {
      const response = await api.get("/Projects", { params });
      return response.data;
    } catch (error) {
      console.error("Error fetching projects:", error);
      throw error;
    }
  },

  async getProjectById(projectId) {
    try {
      const response = await api.get(`/Projects/${projectId}`);
      return response.data;
    } catch (error) {
      console.error("Error fetching project:", error);
      throw error;
    }
  },

  async getProjectStats() {
    try {
      const response = await api.get("/Projects/stats");
      return response.data;
    } catch (error) {
      console.error("Error fetching project stats:", error);
      throw error;
    }
  },

  async createProject(projectData) {
    try {
      const response = await api.post("/Projects", projectData);
      return response.data;
    } catch (error) {
      console.error("Error creating project:", error);
      throw error;
    }
  },

  async updateProject(id, projectData) {
    try {
      console.log("Updating project:", id, projectData); // ← Добавьте это
      const response = await api.put(`/Projects/${id}`, projectData);
      return response.data;
    } catch (error) {
      console.error("Error updating project:", error);
      console.error("Error response:", error.response?.data); // ← И это
      throw error;
    }
  },

  async deleteProject(id) {
    try {
      await api.delete(`/Projects/${id}`);
    } catch (error) {
      console.error("Error deleting project:", error);
      throw error;
    }
  },
};
