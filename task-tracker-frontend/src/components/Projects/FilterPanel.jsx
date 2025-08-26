import { useState } from "react";

const FilterPanel = ({
  filters,
  onFilterChange,
  onSortChange,
  onViewChange,
  onSearch,
  onCreateProject,
}) => {
  const [searchTerm, setSearchTerm] = useState("");

  const handleSearch = (e) => {
    const value = e.target.value;
    setSearchTerm(value);
    onSearch(value);
  };

  return (
    <div className="bg-white rounded-lg shadow-sm p-4 mb-6">
      {/* Первая строка - фильтры и кнопка создания */}
      <div className="flex items-center justify-between mb-4">
        <div className="flex items-center space-x-2">
          <button
            onClick={() => onFilterChange(null)}
            className={`px-3 py-1 rounded-lg text-sm font-medium ${
              filters.status === null
                ? "bg-blue-600 text-white"
                : "bg-gray-200 text-gray-700 hover:bg-gray-300"
            }`}
          >
            Все
          </button>
          <button
            onClick={() => onFilterChange("Active")}
            className={`px-3 py-1 rounded-lg text-sm font-medium ${
              filters.status === "Active"
                ? "bg-blue-600 text-white"
                : "bg-gray-200 text-gray-700 hover:bg-gray-300"
            }`}
          >
            Активные
          </button>
          <button
            onClick={() => onFilterChange("Completed")}
            className={`px-3 py-1 rounded-lg text-sm font-medium ${
              filters.status === "Completed"
                ? "bg-blue-600 text-white"
                : "bg-gray-200 text-gray-700 hover:bg-gray-300"
            }`}
          >
            Завершенные
          </button>
          <button
            onClick={() => onFilterChange("Inactive")}
            className={`px-3 py-1 rounded-lg text-sm font-medium ${
              filters.status === "Inactive"
                ? "bg-blue-600 text-white"
                : "bg-gray-200 text-gray-700 hover:bg-gray-300"
            }`}
          >
            На паузе
          </button>
                  <button
          onClick={onCreateProject}
          className="px-10.5 py-1 bg-green-600 text-white rounded-lg text-sm font-medium hover:bg-green-700 flex items-center"
        >
          <span className="mr-2">+</span>
          Создать проект
        </button>
        </div>


      </div>

      {/* Вторая строка - переключение режима, сортировка и поиск */}
      <div className="flex items-center space-x-4">
        {/* Переключение режима */}
        <div className="flex items-center space-x-2">
          <button
            onClick={() => onViewChange(true)}
            className={`p-2 rounded-lg text-sm font-medium ${
              filters.gridView
                ? "bg-blue-600 text-white"
                : "bg-gray-200 text-gray-700 hover:bg-gray-300"
            }`}
          >
            Сетка
          </button>
          <button
            onClick={() => onViewChange(false)}
            className={`p-2 rounded-lg text-sm font-medium ${
              !filters.gridView
                ? "bg-blue-600 text-white"
                : "bg-gray-200 text-gray-700 hover:bg-gray-300"
            }`}
          >
            Список
          </button>
        </div>

        {/* Сортировка */}
        <div className="flex items-center space-x-2">
          <select
            value={filters.sortBy}
            onChange={(e) =>
              onSortChange(e.target.value, filters.sortDescending)
            }
            className="px-3 py-1 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          >
            <option value="createdAt">По дате создания</option>
            <option value="name">По названию</option>
            <option value="status">По статусу</option>
          </select>
        </div>

        {/* Поиск */}
        <div className="flex items-center space-x-2">
          <div className="relative">
            <input
              type="text"
              placeholder="Поиск проектов..."
              value={searchTerm}
              onChange={handleSearch}
              className="pl-5 pr-4 py-1.5 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 w-64 text-sm"
            />
          </div>
        </div>
      </div>
    </div>
  );
};

export default FilterPanel;
