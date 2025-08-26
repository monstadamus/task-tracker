import { useDrag } from "react-dnd";
import { useState } from "react";
import EditObjectiveModal from "../Projects/EditOjectiveModal";

const ObjectiveCard = ({ objective, onMoveObjective, projectId, onObjectiveUpdated }) => {
  const [isEditModalOpen, setIsEditModalOpen] = useState(false);
  const [{ isDragging }, drag] = useDrag(() => ({
    type: "objective",
    item: { id: objective.id },
    collect: (monitor) => ({
      isDragging: !!monitor.isDragging(),
    }),
  }));

  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleDateString("ru-RU");
  };

  const getPriorityColor = (priority) => {
    if (typeof priority === "number") {
      switch (priority) {
        case 0:
          return "bg-green-100 text-green-800";
        case 1:
          return "bg-blue-100 text-blue-800";
        case 2:
          return "bg-orange-100 text-orange-800";
        case 3:
          return "bg-red-100 text-red-800";
        default:
          return "bg-gray-100 text-gray-800";
      }
    }
    switch (priority) {
      case "Low":
        return "bg-green-100 text-green-800";
      case "Medium":
        return "bg-blue-100 text-blue-800";
      case "High":
        return "bg-orange-100 text-orange-800";
      case "Critical":
        return "bg-red-100 text-red-800";
      default:
        return "bg-gray-100 text-gray-800";
    }
  };

  const getPriorityText = (priority) => {
    if (typeof priority === "number") {
      switch (priority) {
        case 0:
          return "Низкий";
        case 1:
          return "Средний";
        case 2:
          return "Высокий";
        case 3:
          return "Критический";
        default:
          return "Средний";
      }
    }
    switch (priority) {
      case "Low":
        return "Низкий";
      case "Medium":
        return "Средний";
      case "High":
        return "Высокий";
      case "Critical":
        return "Критический";
      default:
        return priority;
    }
  };

  return (
    <>
      <div
        ref={drag}
        className={`bg-white rounded-lg border border-gray-200 p-3 hover:shadow-md transition-shadow cursor-move group relative ${
          isDragging ? "opacity-50 scale-95" : "opacity-100"
        }`}
        style={{
          transition: 'transform 0.2s, opacity 0.2s, box-shadow 0.2s'
        }}
      >
        <div className="flex justify-between items-start mb-2">
          <h4 className="font-semibold text-gray-800 text-sm flex-1 pr-2 truncate">
            {objective.title}
          </h4>
          
          {/* Контейнер для приоритета и кнопки редактирования */}
          <div className="flex items-center">
            {/* Приоритет - всегда видим, но сдвигается при наведении */}
            <span
              className={`px-2 py-1 rounded-full text-xs transition-all duration-200 ${getPriorityColor(
                objective.priority
              )} group-hover:mr-7`}
            >
              {getPriorityText(objective.priority)}
            </span>
            
            {/* Кнопка редактирования - появляется при наведении */}
            <button
              onClick={(e) => {
                e.stopPropagation();
                setIsEditModalOpen(true);
              }}
              className="absolute right-2 opacity-0 group-hover:opacity-100 transition-opacity p-1 text-gray-400 hover:text-blue-600 z-10"
              title="Редактировать задачу"
              style={{ top: '10px' }}
            >
              <svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor">
                <path d="M3 17.25V21h3.75L17.81 9.94l-3.75-3.75L3 17.25zM20.71 7.04c.39-.39.39-1.02 0-1.41l-2.34-2.34a.9959.9959 0 0 0-1.41 0l-1.83 1.83 3.75 3.75 1.83-1.83z"/>
              </svg>
            </button>
          </div>
        </div>

        {objective.description && (
          <p className="text-gray-600 text-xs mb-3 line-clamp-2">
            {objective.description}
          </p>
        )}

        <div className="flex justify-between items-center text-xs text-gray-500">
          <span>Срок: {formatDate(objective.dueDate)}</span>
          <span>{objective.assigneeName || 'Не назначен'}</span>
        </div>

        {/* Индикатор перетаскивания */}
        <div className="absolute bottom-2 right-2 text-gray-300 group-hover:text-gray-400">
          <svg width="12" height="12" viewBox="0 0 24 24" fill="currentColor">
            <path d="M8 6h8v2H8zm0 4h8v2H8zm0 4h8v2H8z"/>
          </svg>
        </div>
      </div>

      <EditObjectiveModal
        isOpen={isEditModalOpen}
        onClose={() => setIsEditModalOpen(false)}
        objective={objective}
        projectId={projectId}
        onObjectiveUpdated={onObjectiveUpdated}
      />
    </>
  );
};

export default ObjectiveCard;