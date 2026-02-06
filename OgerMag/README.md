# OgerMag Casino Project Structure

## Project Overview
OgerMag is a C# console-based casino application with multiple games and user authentication.

## Solution Structure

### 1. **Client.UI** (Console Application)
- Entry point for the application
- User interface and game logic
- Files:
  - `Program.cs` - Main entry point, authentication flow
  - `User.cs` - User model with credentials and balance
  - `AuthManager.cs` - Authentication and registration logic
  - `MoneyManager.cs` - Money operations and validation
  - `CasinoGames.cs` - All casino game implementations
  - `Enemy.cs` - Enemy AI for dice games
  - `RenderUI.cs` - Console UI rendering and messages
  - `Animated.cs` - Animation effects

### 2. **OgerMag.Models** (Class Library)
- Shared data models
- Files:
  - `Hero.cs` - Hero character model with properties

### 3. **BackEnd.Core** (Class Library)
- Backend infrastructure and interfaces
- Prepared for PostgreSQL integration
- Files:
  - `DatabaseContext.cs` - Future EF Core DbContext
  - `PostgresConnection.cs` - PostgreSQL connection configuration
  - `Models/Repositories/IRegistrationRepository.cs` - User registration interface
  - `Models/Repositories/IBalanceRepository.cs` - User balance interface

### 4. **BackEnd.mongo** (Class Library)
- MongoDB integration (current data layer)
- Files:
  - `MongoData.cs` - MongoDB operations for hero data

## Data Flow

```
User Input (Console)
    ↓
Program.cs (Authentication & Game Selection)
    ↓
AuthManager.cs (Login/Register)
    ↓
CasinoGames.cs (Game Logic)
    ↓
MoneyManager.cs (Balance Updates)
    ↓
RenderUI.cs (Display Results)
```

## Game Types Implemented

1. **Roulette** - Color betting (Red/Black/Green)
2. **Ukrainian Roulette** - Risk-based progressive wins
3. **Slot Machine** - Fruit symbol matching
4. **BlackJack** - Card game with dealer
5. **Higher/Lower** - Number prediction game

## Future Enhancements

### PostgreSQL Integration
- Replace MongoDB with PostgreSQL
- Implement Entity Framework Core
- Use repository pattern with interfaces in `BackEnd.Core`
- Persistent user data and game history

### Security Improvements
- Password hashing (BCrypt/Argon2)
- Token-based authentication
- Input validation and sanitization

### Features to Add
- User profiles and statistics
- Leaderboards
- Achievement system
- Game history
- Account recovery

## Configuration Files

- `.sln` - Visual Studio solution
- `.csproj` files - Project configuration
- `.gitignore` - Git ignore rules

## Removed Files
- `HeroInfo.cs` - Deprecated, functionality moved to Hero.cs
- `IHeroInfo.cs` - Unused interface
- `Dockerfile` - Not needed for local development

## Current Status
✅ Build: Successful (0 errors, 0 warnings)
✅ All games functional with proper money management
✅ Authentication system working
✅ Structure prepared for PostgreSQL migration
