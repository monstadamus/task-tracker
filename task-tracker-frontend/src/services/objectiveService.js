import api from "./api";

export const objectiveService = {
  async getProjectObjectives(projectId, status = null) {
    try {
      const params = status ? { status } : {};
      const response = await api.get(`/projects/${projectId}/objectives`, {
        params,
      });
      return response.data;
    } catch (error) {
      console.error("Error fetching objectives:", error);
      throw error;
    }
  },

  async createObjective(projectId, objectiveData) {
    try {
      const response = await api.post(
        `/projects/${projectId}/objectives`,
        objectiveData
      );
      return response.data;
    } catch (error) {
      console.error("Error creating objective:", error);
      throw error;
    }
  },

  async updateObjective(projectId, objectiveId, objectiveData) {
    try {
      console.log("Updating objective:", {
        projectId,
        objectiveId,
        objectiveData,
      });
      const response = await api.put(
        `/projects/${projectId}/objectives/${objectiveId}`,
        objectiveData
      );
      return response.data;
    } catch (error) {
      console.error("Error updating objective:", error);
      if (error.response) {
        console.error("Response data:", error.response.data);
        console.error("Response status:", error.response.status);
      }
      throw error;
    }
  },

  async deleteObjective(projectId, objectiveId) {
    try {
      await api.delete(`/projects/${projectId}/objectives/${objectiveId}`);
    } catch (error) {
      console.error("Error deleting objective:", error);
      throw error;
    }
  },
};
