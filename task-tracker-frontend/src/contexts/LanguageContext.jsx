import { createContext, useContext, useState, useEffect } from 'react';

const LanguageContext = createContext();

export const useLanguage = () => {
  const context = useContext(LanguageContext);
  if (!context) {
    throw new Error('useLanguage must be used within a LanguageProvider');
  }
  return context;
};

export const LanguageProvider = ({ children }) => {
  const [language, setLanguage] = useState(() => {
    // Пробуем получить язык из localStorage
    const savedLanguage = localStorage.getItem('appLanguage');
    return savedLanguage || 'ru';
  });

  const [translations, setTranslations] = useState({});

  useEffect(() => {
    // Загрузка переводов
    const loadTranslations = async () => {
      try {
        const response = await import(`../../src/components/Locales/${language}.json`);
        setTranslations(response.default);
      } catch (error) {
        console.error('Error loading translations:', error);
        // Fallback на русский если язык не найден
        if (language !== 'ru') {
          const ruResponse = await import('../../src/components/Locales/ru.json');
          setTranslations(ruResponse.default);
        }
      }
    };

    loadTranslations();
  }, [language]);

  const changeLanguage = (newLanguage) => {
    setLanguage(newLanguage);
    localStorage.setItem('appLanguage', newLanguage);
  };

  const t = (key) => {
    // Получение перевода по ключу
    const keys = key.split('.');
    let value = translations;
    
    for (const k of keys) {
      if (value && value[k] !== undefined) {
        value = value[k];
      } else {
        return key; // Возвращает ключ если перевод не найден
      }
    }
    
    return value;
  };

  const value = {
    language,
    changeLanguage,
    t
  };

  return (
    <LanguageContext.Provider value={value}>
      {children}
    </LanguageContext.Provider>
  );
};