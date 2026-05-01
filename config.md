.
## mail
mail host = "fps60y@gmail.com"
mail pass = "srom cmoq njgw bbav"






## api key gemini ==================
curl "https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent" \
  -H 'Content-Type: application/json' \
  -H 'X-goog-api-key: AIzaSyB_uZvJnylXCtNW51ISVJV1HboA5p1hHWU' \
  -X POST \
  -d '{
    "contents": [
      {
        "parts": [
          {
            "text": "Explain how AI works in a few words"
          }
        ]
      }
    ]
  }'