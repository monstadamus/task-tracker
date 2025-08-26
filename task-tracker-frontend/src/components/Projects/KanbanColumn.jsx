import { useDrop } from 'react-dnd';
import ObjectiveCard from './ObjectiveCard';

const KanbanColumn = ({ title, objectives, status, color, onAddObjective, onMoveObjective, projectId, onObjectiveUpdated }) => {
  const [{ isOver }, drop] = useDrop(() => ({
    accept: 'objective',
    drop: (item) => {
      onMoveObjective(item.id, status);
    },
    collect: (monitor) => ({
      isOver: !!monitor.isOver()
    })
  }));

  const getColorClasses = (color) => {
    switch (color) {
      case 'blue': return 'border-blue-200 bg-blue-50';
      case 'yellow': return 'border-yellow-200 bg-yellow-50';
      case 'green': return 'border-green-200 bg-green-50';
      default: return 'border-gray-200 bg-gray-50';
    }
  };

  const getHoverColor = (color) => {
    switch (color) {
      case 'blue': return 'bg-blue-100 border-blue-300';
      case 'yellow': return 'bg-yellow-100 border-yellow-300';
      case 'green': return 'bg-green-100 border-green-300';
      default: return 'bg-gray-100 border-gray-300';
    }
  };

  return (
    <div 
      ref={drop}
      className={`
        rounded-lg border-2 p-4 min-h-[500px] 
        transition-all duration-200
        ${getColorClasses(color)}
        ${isOver ? `${getHoverColor(color)} scale-105` : ''}
      `}
    >
      <div className="flex items-center justify-between mb-4">
        <h3 className="font-semibold text-gray-800">
          {title} <span className="text-gray-500">({objectives.length})</span>
        </h3>
        <button
          onClick={onAddObjective}
          className="w-6 h-6 bg-white border border-gray-300 rounded-full flex items-center justify-center hover:bg-gray-100 text-lg transition-colors"
          title="Добавить задачу"
        >
          +
        </button>
      </div>

      <div className="space-y-3">
        {objectives.map((objective) => (
          <ObjectiveCard 
            key={objective.id} 
            objective={objective} 
            onMoveObjective={onMoveObjective}
            projectId={projectId}
            onObjectiveUpdated={onObjectiveUpdated}
          />
        ))}
        
        {objectives.length === 0 && (
          <div className={`text-center text-gray-500 py-8 rounded border-2 border-dashed ${
            isOver ? 'bg-white border-blue-300' : 'border-transparent'
          }`}>
            {isOver ? 'Отпустите чтобы переместить' : 'Нет задач'}
          </div>
        )}
      </div>
    </div>
  );
};

export default KanbanColumn;