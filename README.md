# ModelHost - Многопользовательская сетевая игра

## Описание
ModelHost - это прототип многопользовательской сетевой игры, которая построенная на Unity с использованием Mirror для сетевого взаимодействия и Zenject для внедрения зависимостей.

## Архитектура

### Основные технологии:
- **Unity 2022.3.60f1** - игровой движок
- **Mirror** - сетевая библиотека
- **Zenject** - Dependency Injection контейнер
- **Universal Render Pipeline (URP)** - система рендеринга

### Структура проекта:
```
Assets/Scripts/
├── Core/           # Основная логика приложения
├── Network/        # Сетевая функциональность
├── UI/            # Пользовательский интерфейс
├── Data/          # Конфигурация и данные
└── Entities/      # Игровые объекты
```

## Настройка системы внедрения зависимостей

### Проблема
Mirror создает игроков напрямую, минуя Zenject, что не позволяет автоматически внедрять зависимости в компоненты игрока.

### Решение
Используется `CustomNetworkManager`, который переопределяет методы создания игроков и правильно внедряет зависимости через Zenject. преднозначен для сервера. 
Для иньекции зависимостей прифабов клиента используйте компонент `NetworkObjectInjector` 

### Настройка:

1. **Создайте CustomNetworkManager на сцене:**
   - Добавьте GameObject с компонентом `Network.CustomNetworkManager`
   - Настройте его как NetworkManager (транспорт, префабы и т.д.)
   - Убедитесь, что он зарегистрирован в Zenject через GameInstaller

2. **Настройте GameInstaller:**
   - Добавьте GameObject с компонентом `Core.GameInstaller`
   - Назначьте ссылки на все сервисы и ScriptableObject'ы
   - Укажите ссылку на `CustomNetworkManager`

3. **Настройте ScriptableObject'ы:**
   - Создайте `NetworkConfig` с настройками сети
   - Создайте `PrefabsCollection` с префабами

4. **Добавьте зависимости в компоненты игрока:**
   ```csharp
   [Inject] private IMessageBroker _messageBroker;
   [Inject] private UIManager _uiManager;
   [Inject] private IPrefabsCollection _prefabsCollection;
   ```

## Как это работает

### Последовательность создания игрока:
```
1. Клиент подключается к серверу
   ↓
2. Mirror вызывает CustomNetworkManager.OnServerAddPlayer()
   ↓
3. CustomNetworkManager создает игрока через _container.InstantiatePrefab() 
   ↓
4. Zenject автоматически внедряет зависимости в PlayerNetworkController
   ↓
5. Игрок появляется в игре с работающими зависимостями
```

## Исправленные ошибки

### CustomNetworkManager:
- ✅ Исправлена сигнатура метода OnServerAddPlayer
- ✅ Исправлен вызов InstantiatePrefab с правильными параметрами

## Запуск игры

1. Откройте сцену с настроенным GameInstaller
2. Нажмите Play
3. Используйте UI для подключения к серверу или создания хоста

## Основные возможности

- ✅ Многопользовательская игра (до 4 игроков)
- ✅ Система чата
- ✅ Движение персонажа
- ✅ Спавн объектов
- ✅ Правильное внедрение зависимостей

## Полезные ссылки

- [Mirror Documentation](https://mirror-networking.gitbook.io/docs/)
- [Zenject Documentation](https://github.com/modesttree/Zenject)
- [Unity Manual](https://docs.unity3d.com/Manual/)
