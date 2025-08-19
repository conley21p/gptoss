#!/usr/bin/env python3
"""
Example usage of the GPTOSSInference class

This script demonstrates how to use the GPTOSSInference class
programmatically in your own Python code.
"""

from gpt_oss_inference import GPTOSSInference


def main():
    """Example usage of the GPTOSSInference class."""
    
    # Initialize the inference engine
    # Make sure you have downloaded the model and tokenizer first
    model_path = "./models/gpt-oss-20b-onnx/model.onnx"
    tokenizer_path = "./models/gpt-oss-20b-onnx/tokenizer"
    
    try:
        print("Initializing GPT-OSS inference engine...")
        inference_engine = GPTOSSInference(model_path, tokenizer_path)
        
        # Example 1: Generate text with default parameters
        print("\n=== Example 1: Basic Text Generation ===")
        prompt = "The future of artificial intelligence is"
        response = inference_engine.generate_text(prompt, max_length=50)
        print(f"Prompt: {prompt}")
        print(f"Response: {response[0] if response else 'Failed to generate'}")
        
        # Example 2: Generate text with custom parameters
        print("\n=== Example 2: Custom Parameters ===")
        prompt = "Write a haiku about programming:"
        response = inference_engine.generate_text(
            prompt=prompt,
            max_length=30,
            temperature=0.9,
            top_p=0.95,
            do_sample=True,
            num_return_sequences=1
        )
        print(f"Prompt: {prompt}")
        print(f"Response: {response[0] if response else 'Failed to generate'}")
        
        # Example 3: Generate multiple responses
        print("\n=== Example 3: Multiple Responses ===")
        prompt = "The best way to learn machine learning is"
        responses = inference_engine.generate_text(
            prompt=prompt,
            max_length=40,
            temperature=1.0,
            top_p=0.9,
            do_sample=True,
            num_return_sequences=3
        )
        print(f"Prompt: {prompt}")
        for i, response in enumerate(responses, 1):
            print(f"Response {i}: {response}")
        
        # Example 4: Creative writing
        print("\n=== Example 4: Creative Writing ===")
        prompt = "Once upon a time, in a world where robots could dream,"
        response = inference_engine.generate_text(
            prompt=prompt,
            max_length=100,
            temperature=0.8,
            top_p=0.9,
            do_sample=True,
            num_return_sequences=1
        )
        print(f"Prompt: {prompt}")
        print(f"Story: {response[0] if response else 'Failed to generate'}")
        
    except FileNotFoundError as e:
        print(f"Error: {e}")
        print("Please make sure you have downloaded the model and tokenizer.")
        print("See README.md for download instructions.")
    except Exception as e:
        print(f"Unexpected error: {e}")


if __name__ == "__main__":
    main() 