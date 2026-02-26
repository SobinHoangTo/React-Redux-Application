import axios from "axios";

const URL = "https://jsonplaceholder.typicode.com/posts";

export const getPosts = async () => {
  const response = await axios.get(URL);
  return response.data;
};

export const createPost = async (post) => {
  const response = await axios.post(URL, post);
  return response.data;
};