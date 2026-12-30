using System;
using System.Numerics;
using System.Numerics.Tensors;
using Microsoft.Extensions.AI;
using OllamaSharp;

public class EmbeddingClass
{
	public async Task EmbeddingClassMethod()
	{
        string input1 = "";
        string input2 = "";
        while(input1 != "End" && input1 != "End")
        {
            input1 = Console.ReadLine();
            input2 = Console.ReadLine();
            IEmbeddingGenerator<string, Embedding<float>> generator = new OllamaApiClient(new Uri("http://localhost:11434/"), "embeddinggemma");

            GeneratedEmbeddings<Embedding<float>> vector = await generator.GenerateAsync([input1,input2]);

            float similarity = TensorPrimitives.CosineSimilarity(vector[0].Vector.Span, vector[1].Vector.Span);

            Console.WriteLine(similarity);
        }
    }
}