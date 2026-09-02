# Personal AI Life Assistant 🤖

An intelligent personal assistant platform that helps you manage daily routines, 
track learning goals (LeetCode), organize your calendar, and receive smart reminders 
—all powered by AI agents and cloud-native architecture.

## 🎯 Features

### Phase 1 (MVP)
- 📚 **Learning Tracker** — Log LeetCode problems, track solve rate, store solutions
- 🎯 **Daily Routines** — Create morning/evening checklists and habit trackers
- 📅 **Calendar Management** — Schedule events, view week/month, set reminders
- 🔔 **Smart Reminders** — Email/SMS notifications at optimal times
- 📊 **Dashboard** — Centralized web UI for all tasks and goals

### Phase 2 (Coming Soon)
- 🧠 AI agent for LeetCode problem recommendations
- 🗓️ Calendar optimization agent (auto-schedule study/workout blocks)
- 💬 Chat interface to interact with your data
- 📈 Progress analytics and insights

### Phase 3 (Future)
- Autonomous weekly planning agent
- Slack/Teams integration for notifications
- Mobile app companion
- Multi-device sync

## 🛠️ Tech Stack

- **Backend:** .NET 8 Minimal API
- **Frontend:** React / Blazor (TBD)
- **Database:** PostgreSQL / SQLite
- **Containerization:** Docker
- **Cloud:** AWS (ECS Fargate, RDS, ALB)
- **Background Jobs:** Hangfire / System.Timers
- **Notifications:** AWS SES / SendGrid
- **CI/CD:** GitHub Actions

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- Docker & Docker Compose
- PostgreSQL (or SQLite)
- Git

### Local Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/personal-ai-assistant.git
   cd personal-ai-assistant
   ```

2. **Install dependencies**
   ```bash
   dotnet restore
   ```

3. **Setup database**
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. **Run the API**
   ```bash
   dotnet run --project src/PersonalAssistant.Api
   ```

5. **Access the app**
   - API: `http://localhost:5000`
   - Swagger UI: `http://localhost:5000/swagger`

### Docker Setup

```bash
# Build Docker image
docker build -t personal-ai-assistant:latest .

# Run container
docker run -p 5000:5000 -e DATABASE_URL=postgresql://... personal-ai-assistant:latest
```

## 📚 Project Structure

```
personal-ai-assistant/
├── src/
│   ├── PersonalAssistant.Api/          # REST API layer
│   ├── PersonalAssistant.Core/         # Business logic
│   ├── PersonalAssistant.Data/         # Database layer
│   └── PersonalAssistant.Workers/      # Background jobs (reminders)
├── tests/                               # Unit/integration tests
├── Dockerfile                           # Container configuration
├── docker-compose.yml                   # Local dev environment
├── README.md                            # This file
├── .gitignore                           # Git ignore rules
└── LICENSE                              # MIT License
```

## 🔌 API Endpoints (Phase 1)

```
POST   /api/routines           — Create daily routine
GET    /api/routines           — List routines
PUT    /api/routines/{id}      — Update routine
DELETE /api/routines/{id}      — Delete routine

POST   /api/goals              — Log learning goal
GET    /api/goals              — Get goals
PUT    /api/goals/{id}         — Update goal

POST   /api/events             — Create calendar event
GET    /api/events             — Get calendar events
DELETE /api/events/{id}        — Delete event

POST   /api/reminders          — Schedule reminder
GET    /api/reminders          — Get reminders
```

## 📊 Database Schema (Phase 1)

```sql
-- Daily Routines
CREATE TABLE routines (
  id UUID PRIMARY KEY,
  title VARCHAR(255),
  time TIME,
  description TEXT,
  is_active BOOLEAN,
  created_at TIMESTAMP
);

-- Learning Goals (LeetCode)
CREATE TABLE learning_goals (
  id UUID PRIMARY KEY,
  problem_id INT,
  problem_title VARCHAR(255),
  difficulty VARCHAR(50),
  status VARCHAR(50), -- pending, solving, solved
  solution_url TEXT,
  created_at TIMESTAMP
);

-- Calendar Events
CREATE TABLE calendar_events (
  id UUID PRIMARY KEY,
  title VARCHAR(255),
  start_time TIMESTAMP,
  end_time TIMESTAMP,
  description TEXT,
  created_at TIMESTAMP
);

-- Reminders
CREATE TABLE reminders (
  id UUID PRIMARY KEY,
  message VARCHAR(500),
  scheduled_time TIMESTAMP,
  recipient_email VARCHAR(255),
  status VARCHAR(50), -- pending, sent, failed
  created_at TIMESTAMP
);
```

## 🐳 Deployment

### To AWS ECS (Phase 2)
1. Push Docker image to ECR
2. Create ECS cluster & task definition
3. Deploy service with ALB
4. Configure domain with Route53

See [DEPLOYMENT.md](./DEPLOYMENT.md) for detailed steps.

## 📈 Roadmap

- [ ] Phase 1: MVP (routines, goals, calendar, reminders)
- [ ] Phase 2: AI agents (LeetCode advisor, calendar optimizer)
- [ ] Phase 3: Chat interface & analytics
- [ ] Phase 4: Mobile app & integrations

## 🤝 Contributing

This is a personal project, but feel free to fork and adapt!

## 📄 License

MIT License — See [LICENSE](./LICENSE) file for details.

## 👨‍💻 Author

**Praveen Jalasutram**  
- Email: praveenkumarj464@gmail.com
- LinkedIn: [linkedin.com/in/praveen-jalasutram](https://linkedin.com/in/praveen-jalasutram)
- GitHub: [@praveenjalasutram](https://github.com/praveenjalasutram)

## 📞 Support

For issues or questions, please open a GitHub issue.

---

**Status:** 🚧 Under Development (Phase 1)  
**Last Updated:** September 2026
