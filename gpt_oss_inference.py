#!/usr/bin/env python3
"""
GPT-OSS-20B-ONNX Local Inference Script

This script provides a minimalistic interface to run the GPT-OSS-20B-ONNX model
locally using ONNX Runtime. It supports text generation with configurable parameters.

Requirements:
- Python 3.8+
- onnxruntime
- numpy
- transformers (for tokenizer)

Usage:
    python gpt_oss_inference.py --prompt "Your prompt here"
    python gpt_oss_inference.py --interactive
"""

import argparse
import os
import sys
import time
from typing import List, Optional, Tuple
import numpy as np
import onnxruntime as ort
from transformers import AutoTokenizer


class GPTOSSInference:
    """
    A class to handle GPT-OSS-20B-ONNX model inference using ONNX Runtime.
    
    This class provides methods to load the model, tokenize input text,
    and generate text completions with configurable parameters.
    """
    
    def __init__(self, model_path: str, tokenizer_path: str):
        """
        Initialize the GPT-OSS inference engine.
        
        Args:
            model_path (str): Path to the ONNX model file
            tokenizer_path (str): Path to the tokenizer directory
        """
        self.model_path = model_path
        self.tokenizer_path = tokenizer_path
        self.session = None
        self.tokenizer = None
        self.model_input_names = None
        self.model_output_names = None
        
        # Load the model and tokenizer
        self._load_model()
        self._load_tokenizer()
    
    def _load_model(self):
        """Load the ONNX model using ONNX Runtime."""
        try:
            print(f"Loading ONNX model from: {self.model_path}")
            
            # Configure ONNX Runtime session options
            session_options = ort.SessionOptions()
            session_options.graph_optimization_level = ort.GraphOptimizationLevel.ORT_ENABLE_ALL
            session_options.execution_mode = ort.ExecutionMode.ORT_PARALLEL
            
            # Create the inference session
            self.session = ort.InferenceSession(
                self.model_path,
                session_options,
                providers=['CPUExecutionProvider']  # Use CPU by default
            )
            
            # Get model input/output information
            self.model_input_names = [input.name for input in self.session.get_inputs()]
            self.model_output_names = [output.name for output in self.session.get_outputs()]
            
            print(f"Model loaded successfully!")
            print(f"Input names: {self.model_input_names}")
            print(f"Output names: {self.model_output_names}")
            
        except Exception as e:
            print(f"Error loading model: {e}")
            sys.exit(1)
    
    def _load_tokenizer(self):
        """Load the tokenizer for text processing."""
        try:
            print(f"Loading tokenizer from: {self.tokenizer_path}")
            self.tokenizer = AutoTokenizer.from_pretrained(self.tokenizer_path)
            
            # Set padding token if not present
            if self.tokenizer.pad_token is None:
                self.tokenizer.pad_token = self.tokenizer.eos_token
                
            print("Tokenizer loaded successfully!")
            
        except Exception as e:
            print(f"Error loading tokenizer: {e}")
            sys.exit(1)
    
    def generate_text(
        self,
        prompt: str,
        max_length: int = 100,
        temperature: float = 0.7,
        top_p: float = 0.9,
        do_sample: bool = True,
        num_return_sequences: int = 1
    ) -> List[str]:
        """
        Generate text completions based on the input prompt.
        
        Args:
            prompt (str): Input text prompt
            max_length (int): Maximum length of generated text
            temperature (float): Sampling temperature (0.0 to 2.0)
            top_p (float): Top-p sampling parameter (0.0 to 1.0)
            do_sample (bool): Whether to use sampling
            num_return_sequences (int): Number of sequences to return
            
        Returns:
            List[str]: List of generated text completions
        """
        try:
            # Tokenize input prompt
            inputs = self.tokenizer(
                prompt,
                return_tensors="np",
                padding=True,
                truncation=True
            )
            
            input_ids = inputs["input_ids"]
            attention_mask = inputs["attention_mask"]
            
            print(f"Input prompt: {prompt}")
            print(f"Input tokens: {input_ids.shape}")
            
            # Prepare model inputs
            model_inputs = {
                "input_ids": input_ids.astype(np.int64),
                "attention_mask": attention_mask.astype(np.int64)
            }
            
            # Generate text token by token
            generated_sequences = []
            
            for _ in range(num_return_sequences):
                current_input_ids = input_ids.copy()
                current_attention_mask = attention_mask.copy()
                
                for _ in range(max_length - input_ids.shape[1]):
                    # Run inference
                    outputs = self.session.run(
                        self.model_output_names,
                        model_inputs
                    )
                    
                    # Get logits from the last token
                    logits = outputs[0][:, -1, :]
                    
                    if do_sample:
                        # Apply temperature and top-p sampling
                        logits = logits / temperature
                        
                        # Top-p sampling
                        sorted_logits = np.sort(logits, axis=-1)[::-1]
                        cumulative_probs = np.cumsum(sorted_logits, axis=-1)
                        sorted_indices = np.argsort(logits, axis=-1)[::-1]
                        
                        # Find the cutoff point for top-p
                        cutoff = np.sum(cumulative_probs < top_p, axis=-1, keepdims=True)
                        cutoff = np.maximum(cutoff, 1)
                        
                        # Apply top-p mask
                        top_p_mask = np.arange(logits.shape[-1]) < cutoff
                        logits = np.where(top_p_mask, logits, -float('inf'))
                        
                        # Sample from the filtered distribution
                        probs = self._softmax(logits)
                        next_token = np.random.choice(
                            logits.shape[-1],
                            p=probs.flatten()
                        )
                    else:
                        # Greedy decoding
                        next_token = np.argmax(logits, axis=-1)[0]
                    
                    # Append the new token
                    current_input_ids = np.append(
                        current_input_ids,
                        [[next_token]],
                        axis=1
                    )
                    
                    # Update attention mask
                    current_attention_mask = np.append(
                        current_attention_mask,
                        [[1]],
                        axis=1
                    )
                    
                    # Update model inputs for next iteration
                    model_inputs = {
                        "input_ids": current_input_ids.astype(np.int64),
                        "attention_mask": current_attention_mask.astype(np.int64)
                    }
                    
                    # Check for end of sequence
                    if next_token == self.tokenizer.eos_token_id:
                        break
                
                # Decode the generated sequence
                generated_text = self.tokenizer.decode(
                    current_input_ids[0],
                    skip_special_tokens=True
                )
                generated_sequences.append(generated_text)
            
            return generated_sequences
            
        except Exception as e:
            print(f"Error during text generation: {e}")
            return []
    
    def _softmax(self, x: np.ndarray) -> np.ndarray:
        """Compute softmax probabilities."""
        exp_x = np.exp(x - np.max(x, axis=-1, keepdims=True))
        return exp_x / np.sum(exp_x, axis=-1, keepdims=True)
    
    def interactive_mode(self):
        """Run the model in interactive mode for conversation."""
        print("\n=== GPT-OSS-20B-ONNX Interactive Mode ===")
        print("Type 'quit' to exit, 'help' for commands")
        print("Type your prompt and press Enter to generate text\n")
        
        while True:
            try:
                user_input = input("You: ").strip()
                
                if user_input.lower() == 'quit':
                    print("Goodbye!")
                    break
                elif user_input.lower() == 'help':
                    print("Available commands:")
                    print("  quit - Exit the program")
                    print("  help - Show this help message")
                    print("  clear - Clear the conversation")
                    print("\nJust type your prompt to generate text!")
                    continue
                elif user_input.lower() == 'clear':
                    print("\n" + "="*50 + "\n")
                    continue
                elif not user_input:
                    continue
                
                # Generate response
                print("Generating response...")
                start_time = time.time()
                
                responses = self.generate_text(
                    prompt=user_input,
                    max_length=150,
                    temperature=0.7,
                    top_p=0.9,
                    do_sample=True,
                    num_return_sequences=1
                )
                
                generation_time = time.time() - start_time
                
                if responses:
                    print(f"\nGPT-OSS: {responses[0]}")
                    print(f"\nGeneration time: {generation_time:.2f} seconds")
                else:
                    print("Failed to generate response.")
                
                print("\n" + "-"*50 + "\n")
                
            except KeyboardInterrupt:
                print("\n\nGoodbye!")
                break
            except Exception as e:
                print(f"Error: {e}")


def main():
    """Main function to run the GPT-OSS inference script."""
    parser = argparse.ArgumentParser(
        description="Run GPT-OSS-20B-ONNX model locally using ONNX Runtime"
    )
    
    parser.add_argument(
        "--model-path",
        type=str,
        default="./models/gpt-oss-20b-onnx/model.onnx",
        help="Path to the ONNX model file"
    )
    
    parser.add_argument(
        "--tokenizer-path",
        type=str,
        default="./models/gpt-oss-20b-onnx/tokenizer",
        help="Path to the tokenizer directory"
    )
    
    parser.add_argument(
        "--prompt",
        type=str,
        help="Single prompt for text generation"
    )
    
    parser.add_argument(
        "--interactive",
        action="store_true",
        help="Run in interactive mode"
    )
    
    parser.add_argument(
        "--max-length",
        type=int,
        default=100,
        help="Maximum length of generated text"
    )
    
    parser.add_argument(
        "--temperature",
        type=float,
        default=0.7,
        help="Sampling temperature (0.0 to 2.0)"
    )
    
    parser.add_argument(
        "--top-p",
        type=float,
        default=0.9,
        help="Top-p sampling parameter (0.0 to 1.0)"
    )
    
    args = parser.parse_args()
    
    # Check if model and tokenizer paths exist
    if not os.path.exists(args.model_path):
        print(f"Error: Model file not found at {args.model_path}")
        print("Please download the model first. See README.md for instructions.")
        sys.exit(1)
    
    if not os.path.exists(args.tokenizer_path):
        print(f"Error: Tokenizer not found at {args.tokenizer_path}")
        print("Please download the tokenizer first. See README.md for instructions.")
        sys.exit(1)
    
    # Initialize the inference engine
    print("Initializing GPT-OSS-20B-ONNX inference engine...")
    inference_engine = GPTOSSInference(args.model_path, args.tokenizer_path)
    
    if args.interactive:
        # Run in interactive mode
        inference_engine.interactive_mode()
    elif args.prompt:
        # Generate text for a single prompt
        print(f"Generating text for prompt: {args.prompt}")
        start_time = time.time()
        
        responses = inference_engine.generate_text(
            prompt=args.prompt,
            max_length=args.max_length,
            temperature=args.temperature,
            top_p=args.top_p,
            do_sample=True,
            num_return_sequences=1
        )
        
        generation_time = time.time() - start_time
        
        if responses:
            print(f"\nGenerated text: {responses[0]}")
            print(f"\nGeneration time: {generation_time:.2f} seconds")
        else:
            print("Failed to generate text.")
    else:
        # Default to interactive mode
        print("No prompt provided. Starting interactive mode...")
        inference_engine.interactive_mode()


if __name__ == "__main__":
    main() 