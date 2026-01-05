# Project Specification: Political Sentiment Analysis Data Crawler

## Project Overview
A .NET 8 web API application designed to crawl and retrieve comments from YouTube (and Reddit in future) for sentiment analysis of Bangladeshi politicians, specifically focusing on Bangladesh Nationalist Party (BNP) members.

## Project Goals
- Collect user comments from YouTube videos related to Bangladeshi politicians
- Provide structured data for sentiment analysis
- Enable filtering by politician name and data volume control
- Store retrieved data in markdown format for easy access and portability

## Technical Stack
- **Framework**: .NET 8 (ASP.NET Core Web API)
- **Language**: C#
- **Data Storage**: Markdown (.md) files
- **External APIs**: 
  - YouTube Data API v3 (for comment retrieval)
  - Reddit API (future implementation)

## Core Features

### Phase 1 - YouTube Comment Crawler
1. **API Endpoint for Comment Retrieval**
   - Accept politician name as search parameter
   - Accept maximum number of comments to return
   - Fetch comments from YouTube videos related to the politician
   - Return structured comment data

2. **Data Storage**
   - Store retrieved comments in markdown files
   - Organize data by politician name
   - Include metadata (timestamp, video URL, channel name, etc.)

3. **Search Capabilities**
   - Search YouTube videos by politician name
   - Extract comments from relevant videos
   - Filter and limit results based on max count parameter

### Phase 2 - Reddit Integration (Future)
- Integrate Reddit API to crawl posts and comments
- Similar search and filtering capabilities
- Unified data format with YouTube comments

## API Endpoints

### 1. GET /api/comments/youtube
**Description**: Retrieve YouTube comments for a specific politician

**Query Parameters**:
- `politicianName` (string, required) - Name of the Bangladeshi politician
- `maxResults` (integer, required) - Maximum number of comments to retrieve (1-500)
- `orderBy` (string, optional) - Sort order: "relevance" or "time" (default: "relevance")

**Response**:
```json
{
  "politicianName": "string",
  "totalCommentsRetrieved": 0,
  "retrievedAt": "2026-01-05T00:00:00Z",
  "comments": [
    {
      "id": "string",
      "videoId": "string",
      "videoTitle": "string",
      "channelName": "string",
      "author": "string",
      "text": "string",
      "likeCount": 0,
      "publishedAt": "2026-01-05T00:00:00Z",
      "updatedAt": "2026-01-05T00:00:00Z"
    }
  ]
}
```

### 2. GET /api/politicians
**Description**: Get list of tracked politicians

**Response**:
```json
{
  "politicians": [
    {
      "name": "string",
      "totalComments": 0,
      "lastUpdated": "2026-01-05T00:00:00Z"
    }
  ]
}
```

### 3. GET /api/data/{politicianName}
**Description**: Retrieve stored data for a specific politician from markdown files

**Response**: Returns the markdown file content or parsed data

## Data Model

### Comment Entity
```csharp
public class Comment
{
    public string Id { get; set; }
    public string Source { get; set; } // "YouTube" or "Reddit"
    public string VideoId { get; set; }
    public string VideoTitle { get; set; }
    public string ChannelName { get; set; }
    public string Author { get; set; }
    public string Text { get; set; }
    public int LikeCount { get; set; }
    public DateTime PublishedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
```

### Politician Entity
```csharp
public class Politician
{
    public string Name { get; set; }
    public string Party { get; set; } // "BNP"
    public List<Comment> Comments { get; set; }
    public DateTime LastCrawled { get; set; }
}
```

## Markdown Data Storage Format

### File Structure
```
/data
  /youtube
    /{politician-name}.md
  /reddit (future)
    /{politician-name}.md
```

### Markdown File Format Example
```markdown
# Comments for [Politician Name]

**Last Updated**: 2026-01-05 12:00:00 UTC
**Total Comments**: 150
**Source**: YouTube

---

## Comment #1
- **Video**: [Video Title](https://youtube.com/watch?v=VIDEO_ID)
- **Channel**: Channel Name
- **Author**: @username
- **Published**: 2026-01-04 10:30:00
- **Likes**: 25

**Comment Text**:
> Comment content here...

---

## Comment #2
...
```

## Configuration Requirements

### 1. YouTube API Configuration
- API Key for YouTube Data API v3
- Daily quota management
- Error handling for rate limits

### 2. Application Settings (appsettings.json)
```json
{
  "YouTubeAPI": {
    "ApiKey": "YOUR_API_KEY",
    "MaxResultsPerRequest": 100,
    "DefaultMaxResults": 50
  },
  "DataStorage": {
    "BasePath": "./data",
    "FileFormat": "markdown"
  },
  "Politicians": {
    "Party": "BNP",
    "DefaultSearchRegion": "BD"
  }
}
```

## Implementation Phases

### Phase 1: Project Setup (Week 1)
- [ ] Initialize .NET 8 Web API project
- [ ] Set up project structure and dependencies
- [ ] Configure YouTube Data API integration
- [ ] Create data models and entities

### Phase 2: Core Functionality (Week 2-3)
- [ ] Implement YouTube comment retrieval service
- [ ] Create API endpoints
- [ ] Implement markdown file storage system
- [ ] Add input validation and error handling

### Phase 3: Testing & Refinement (Week 4)
- [ ] Unit testing for services
- [ ] Integration testing for API endpoints
- [ ] Performance optimization
- [ ] Documentation

### Phase 4: Reddit Integration (Future)
- [ ] Reddit API integration
- [ ] Unified comment model
- [ ] Extended markdown storage

## Security Considerations
1. Store API keys in environment variables or Azure Key Vault
2. Implement rate limiting on API endpoints
3. Validate and sanitize all user inputs
4. Implement authentication for API access (optional)

## Future Enhancements
1. Database integration (SQL Server/PostgreSQL) for better query performance
2. Real-time comment monitoring
3. Sentiment analysis integration
4. Web dashboard for visualization
5. Export functionality (CSV, JSON, Excel)
6. Scheduled automated crawling
7. Multi-language support (Bengali, English)

## Success Criteria
- Successfully retrieve YouTube comments for specified politicians
- Store data in structured markdown format
- API responds within 2-3 seconds for requests
- Handle at least 500 comments per request
- Proper error handling and logging
- Clear API documentation

## Constraints & Limitations
- YouTube API quota limits (10,000 units/day)
- Markdown files may become large with extensive data
- No real-time streaming (periodic polling required)
- Dependent on YouTube API availability

## Target Politicians (BNP)
Initial focus on major BNP leaders (to be populated):
- Tarique Rahman
- Mirza Fakhrul Islam Alamgir
- Dr. Abdul Moyeen Khan
- Amir Khasru Mahmud Chowdhury
- Others as identified

---

**Document Version**: 1.0
**Created**: January 5, 2026
**Status**: Draft - Awaiting Validation
