import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import { createPost, getPosts } from "../services/postAPI";

export const fetchPosts = createAsyncThunk(
  "posts/fetchPosts",
  async (_, { rejectWithValue }) => {
    try {
      const data = await getPosts();
      return data;
    } catch (error) {
      return rejectWithValue(error.message);
    }
  },
);

export const addPost = createAsyncThunk(
  "posts/addPost",
  async (newPost, { rejectWithValue }) => {
    try {
      const data = await createPost(newPost);
      return data;
    } catch (error) {
      return rejectWithValue(error.message);
    }
  },
);

const initialState = {
  posts: [],
  error: null,
};

const postsSlice = createSlice({
  name: "posts",
  initialState,
  reducers: {},

  extraReducers: (builder) => {
    builder
      .addCase(fetchPosts.fulfilled, (state, action) => {
        state.status = "succeeded";
        state.posts = action.payload;
      })

      .addCase(addPost.fulfilled, (state, action) => {
        state.status = "succeeded";
        state.posts.unshift(action.payload);
      });
  },
});

export default postsSlice.reducer;
