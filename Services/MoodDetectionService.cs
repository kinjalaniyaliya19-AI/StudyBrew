using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace StudyBrew.Services
{
    public class MoodDetectionService
    {
        private readonly MLContext _mlContext;
        private readonly PredictionEngine<SentimentData, SentimentPrediction> _predEngine;

        public MoodDetectionService()
        {
            _mlContext = new MLContext();

            var pipeline = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(SentimentData.Text))
                .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(labelColumnName: "Label", featureColumnName: "Features"));

            var trainingData = new List<SentimentData>
            {
                new SentimentData { Text = "I am sad", Label = true },
                new SentimentData { Text = "I feel bad", Label = true },
                new SentimentData { Text = "I am stressed", Label = true },
                new SentimentData { Text = "I am tired", Label = true },
                new SentimentData { Text = "I am sleepy", Label = true },
                new SentimentData { Text = "I feel lazy", Label = true },
                new SentimentData { Text = "I am exhausted", Label = true },
                new SentimentData { Text = "I feel unmotivated", Label = true },
                new SentimentData { Text = "I am bored", Label = true },
                new SentimentData { Text = "Feeling bored", Label = true },

                new SentimentData { Text = "I am happy", Label = false },
                new SentimentData { Text = "This is great", Label = false },
                new SentimentData { Text = "Feeling amazing", Label = false },
                new SentimentData { Text = "I feel energetic", Label = false },
                new SentimentData { Text = "I am focused", Label = false },
                new SentimentData { Text = "I am excited", Label = false }
            };

            var trainData = _mlContext.Data.LoadFromEnumerable(trainingData);
            var model = pipeline.Fit(trainData);

            _predEngine = _mlContext.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(model);
        }

        public string GetSuggestion(string text)
        {
            var prediction = _predEngine.Predict(new SentimentData { Text = text });
            var lowerText = text?.ToLower() ?? "";


            var sleepyWords = new[] { "sleepy", "drowsy", "need sleep", "dozy" };
            var tiredWords = new[] { "tired", "fatigued", "exhausted", "worn out" };
            var boredWords = new[] { "bored", "boring", "uninterested" };
            var energeticWords = new[] { "energetic", "pumped", "excited", "hyped" };

            if (sleepyWords.Any(w => lowerText.Contains(w)))
            {
                return "😴 Feeling sleepy? It’s okay, our brains get tired too! Try splashing your face with water or moving around for a few minutes. " +
                       "Here’s an energizing beat to wake you up: <a href=\"https://open.spotify.com/track/1f6mZECNZyRkZ9SOqt94Wp\" target=\"_blank\">Focus - Hans Zimmer</a>.";
            }
            else if (boredWords.Any(w => lowerText.Contains(w)))
            {
                return "😐 Feeling bored? That’s a signal your brain needs a little spark! Try changing your study spot, adding some color to your notes, or turning your next task into a mini-challenge. " +
                       "Stay motivated with this relaxing Lo-Fi vibe: <a href='https://open.spotify.com/track/3cySlItpiPiIAzU3NyHCZP' target='_blank'>Lofi Hip Hop - Chillhop Music</a>.";
            }
            else if (tiredWords.Any(w => lowerText.Contains(w)))
            {
                return "💪 Tiredness can sneak up when you’re focused too long! Try drinking a glass of water, doing some deep breathing, or stretching for a minute. " +
                       "Boost your energy with this track: <a href='https://open.spotify.com/track/2X485T9Z5Ly0xyaghN73ed' target='_blank'>Wake Me Up - Avicii</a>.";
            }
            else if (energeticWords.Any(w => lowerText.Contains(w)))
            {
                return "⚡ Love your energy—it’s contagious! Channel it into finishing a key task or helping someone else stay motivated. " +
                       "Keep the fire alive with this pump-up anthem: <a href='https://open.spotify.com/track/6GO4xURe0UoJZ8L5QHgQdT' target='_blank'>Eye of the Tiger - Survivor</a>.";
            }
            else if (prediction.Prediction)
            {
                return "🌟 Sounds like you might be feeling a bit low right now. Take a short walk, stretch your body, and remember—even small wins count big! " +
                       "Here’s something calm to lift your mood: <a href='https://open.spotify.com/track/5xTtaWoae3wi06K5WfVUUH' target='_blank'>Weightless - Marconi Union</a>.";
            }
            else
            {
                return "🎵 You’re doing awesome—don’t forget to give yourself credit! Stay focused by taking short breaks and pacing your energy throughout the session. " +
                       "Keep your flow with this peaceful vibe: <a href='https://open.spotify.com/track/5xTtaWoae3wi06K5WfVUUH' target='_blank'>Weightless - Marconi Union</a>.";
            }

        }

    }

    public class SentimentData
    {
        public bool Label { get; set; }
        public string Text { get; set; }
    }

    public class SentimentPrediction : SentimentData
    {
        [ColumnName("PredictedLabel")]
        public bool Prediction { get; set; }
    }
}
