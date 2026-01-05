# YouTube Crawler API - Setup Guide

## Prerequisites
- .NET 8 SDK
- YouTube Data API v3 Key

## Getting Your YouTube API Key

1. Go to [Google Cloud Console](https://console.cloud.google.com/)
2. Create a new project or select an existing one
3. Enable the "YouTube Data API v3"
4. Go to "Credentials" and create an API Key
5. Copy the API key

## Setup Instructions

### 1. Configure API Key

Edit `appsettings.json` and replace `YOUR_YOUTUBE_API_KEY_HERE` with your actual YouTube API key:

```json
{
  "YouTubeAPI": {
    "ApiKey": "YOUR_ACTUAL_API_KEY_HERE",
    "MaxResultsPerRequest": 100,
    "DefaultMaxResults": 50
  }
}
```

### 2. Restore Dependencies

```powershell
cd YouTubeCrawler.Api
dotnet restore
```

### 3. Build the Project

```powershell
dotnet build
```

### 4. Run the Application

```powershell
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:7000` (or check console output)
- HTTP: `http://localhost:5000` (or check console output)
- Swagger UI: `https://localhost:7000/swagger`

## API Endpoints

### 1. Get YouTube Comments
```
GET /api/comments/youtube?politicianName={name}&maxResults={count}&orderBy={order}
```

**Parameters:**
- `politicianName` (required): Name of the politician (e.g., "Tarique Rahman")
- `maxResults` (optional): Number of comments to retrieve (1-500, default: 50)
- `orderBy` (optional): Sort order - "relevance" or "time" (default: "relevance")

**Example:**
```
GET /api/comments/youtube?politicianName=Tarique Rahman&maxResults=100
```

### 2. Get All Politicians
```
GET /api/politicians
```

Returns list of politicians for whom data has been collected.

### 3. Get Stored Data
```
GET /api/data/{politicianName}
```

Returns the markdown file content for a specific politician.

**Example:**
```
GET /api/data/Tarique Rahman
```

## Project Structure

```
YouTubeCrawler.Api/
├── Controllers/
│   ├── CommentsController.cs    # Comment retrieval endpoints
│   ├── DataController.cs        # Stored data endpoints
│   └── PoliticiansController.cs # Politicians list endpoint
├── Models/
│   ├── Comment.cs               # Comment entity
│   ├── Politician.cs            # Politician entity
│   └── DTOs/
│       ├── CommentRequest.cs
│       ├── CommentResponse.cs
│       └── PoliticianSummary.cs
├── Services/
│   ├── IYouTubeService.cs
│   ├── YouTubeService.cs        # YouTube API integration
│   ├── IMarkdownStorageService.cs
│   └── MarkdownStorageService.cs # Markdown file storage
├── Program.cs                    # Application entry point
├── appsettings.json             # Configuration
└── YouTubeCrawler.Api.csproj   # Project file
```

## Data Storage

Comments are stored in markdown files under:
```
./data/youtube/{politician-name}.md
```

Example: `./data/youtube/tarique-rahman.md`

## Testing the API

### Using Swagger UI
1. Navigate to `https://localhost:7000/swagger`
2. Try the `/api/comments/youtube` endpoint
3. Enter a politician name like "Tarique Rahman"
4. Set maxResults to 50
5. Click "Execute"

### Using cURL
```bash
curl -X GET "https://localhost:7000/api/comments/youtube?politicianName=Tarique%20Rahman&maxResults=50"
```

### Using PowerShell
```powershell
Invoke-RestMethod -Uri "https://localhost:7000/api/comments/youtube?politicianName=Tarique Rahman&maxResults=50" -Method Get
```

## Sample BNP Politicians to Search

- Tarique Rahman
- Mirza Fakhrul Islam Alamgir
- Dr. Abdul Moyeen Khan
- Amir Khasru Mahmud Chowdhury
- Begum Khaleda Zia

## Troubleshooting

### Issue: "YouTube API quota exceeded"
- YouTube API has a daily quota limit (10,000 units per day)
- Each search costs ~100 units, each comment retrieval ~1-5 units
- Solution: Wait for quota reset or request quota increase

### Issue: "No comments found"
- Some videos have comments disabled
- Try different politician names or increase search results

### Issue: API Key not working
- Ensure YouTube Data API v3 is enabled in Google Cloud Console
- Check that API key is correctly copied in appsettings.json
- Verify there are no restrictions on the API key

## Next Steps

1. Test the API with different politician names
2. Review the generated markdown files in `./data/youtube/`
3. Adjust maxResults based on your needs
4. Consider implementing caching to reduce API calls
5. Add Reddit integration (Phase 2)

## Notes

- The API searches for videos related to the politician and extracts comments
- Results are limited by YouTube's comment availability
- Markdown files are overwritten on each new request for the same politician
- Consider backing up data before running new requests
