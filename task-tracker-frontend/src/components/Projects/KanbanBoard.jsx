import { useState, useEffect } from 'react';
import { DndProvider } from 'react-dnd';
import { HTML5Backend } from 'react-dnd-html5-backend';
import KanbanColumn from './KanbanColumn';
import CreateObjectiveModal from './CreateObjectiveModal';
import { objectiveService } from '../../services/objectiveService';

const KanbanBoard = ({ objectives, projectId, onObjectiveUpdate }) => {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedStatus, setSelectedStatus] = useState(null);
  const [localObjectives, setLocalObjectives] = useState(objectives);

  useEffect(() => {
    setLocalObjectives(objectives);
  }, [objectives]);

  const columns = [
    { status: 'ToDo', title: 'К выполнению'},
    { status: 'InProgress', title: 'В процессе'},
    { status: 'Done', title: 'Выполнено'}
  ];
  //, color: 'green' 

  const getObjectivesByStatus = (status) => {
    const statusMap = { 'ToDo': 0, 'InProgress': 1, 'Done': 2 };
    return localObjectives.filter(obj => obj.status === statusMap[status]);
  };

  const moveObjective = async (objectiveId, newStatus) => {
    try {
      const statusMap = { 'ToDo': 0, 'InProgress': 1, 'Done': 2 };
      const numericStatus = statusMap[newStatus];
      
      setLocalObjectives(prev => 
        prev.map(obj => 
          obj.id === objectiveId 
            ? { ...obj, status: numericStatus }
            : obj
        )
      );
      
      await objectiveService.updateObjective(projectId, objectiveId, {
        status: numericStatus
      });
      
      onObjectiveUpdate();
      
    } catch (error) {
      console.error('Error moving objective:', error);
      setLocalObjectives(objectives);
    }
  };

  return (
    <DndProvider backend={HTML5Backend}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-xl font-semibold text-gray-800 pl-1">Доска задач</h2>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          {columns.map((column) => (
            <KanbanColumn
              key={column.status}
              title={column.title}
              objectives={getObjectivesByStatus(column.status)}
              status={column.status}
              color={column.color}
              onAddObjective={() => {
                setSelectedStatus(column.status);
                setIsModalOpen(true);
              }}
              onMoveObjective={moveObjective}
              projectId={projectId}
              onObjectiveUpdated={onObjectiveUpdate}
            />
          ))}
        </div>

        <CreateObjectiveModal
          isOpen={isModalOpen}
          onClose={() => {
            setIsModalOpen(false);
            setSelectedStatus(null);
          }}
          projectId={projectId}
          status={selectedStatus}
          onObjectiveCreated={onObjectiveUpdate}
        />
      </div>
    </DndProvider>
  );
};

export default KanbanBoard;