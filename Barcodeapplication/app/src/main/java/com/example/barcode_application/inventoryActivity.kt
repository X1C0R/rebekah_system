package com.example.barcode_application

import android.os.Bundle
import android.widget.*
import androidx.appcompat.app.AppCompatActivity
import okhttp3.*
import org.json.JSONArray
import java.io.IOException

class InventoryActivity : AppCompatActivity() {

    private val BASE_URL = "https://jlnaxdagxdvtprfnrliz.supabase.co"
    private val API_KEY = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImpsbmF4ZGFneGR2dHByZm5ybGl6Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzkxNjY2NjgsImV4cCI6MjA5NDc0MjY2OH0.Y05yLoWxLa6a-NoYe7wOQtjptPL1SERPVB3UkuqoLXU"

    private lateinit var listView: ListView
    private val productList = ArrayList<String>()
    private lateinit var adapter: ArrayAdapter<String>

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_inventory)

        listView = findViewById(R.id.productListView)

        adapter = ArrayAdapter(
            this,
            android.R.layout.simple_list_item_1,
            productList
        )

        listView.adapter = adapter

        fetchProducts()
    }

    private fun fetchProducts() {

        val client = OkHttpClient()

        val request = Request.Builder()
            .url("$BASE_URL/rest/v1/products?select=*")
            .get()
            .addHeader("apikey", API_KEY)
            .addHeader("Authorization", "Bearer $API_KEY")
            .build()

        client.newCall(request).enqueue(object : Callback {

            override fun onFailure(call: Call, e: IOException) {
                runOnUiThread {
                    Toast.makeText(
                        this@InventoryActivity,
                        "Error: ${e.message}",
                        Toast.LENGTH_SHORT
                    ).show()
                }
            }

            override fun onResponse(call: Call, response: Response) {

                val body = response.body?.string()
                if (!response.isSuccessful || body == null) return

                val jsonArray = JSONArray(body)

                productList.clear()

                for (i in 0 until jsonArray.length()) {

                    val item = jsonArray.getJSONObject(i)

                    val barcode = item.optString("barcode", "")
                    val name = item.optString("name", "No Name")
                    val brand = item.optString("brand", "")
                    val category = item.optString("category", "")
                    val price = item.optDouble("price", 0.0)
                    val quantity = item.optInt("quantity", 0)

                    productList.add(
                        "📦 $name\n" +
                                "🏷️ $barcode\n" +
                                "🏭 $brand | 📂 $category\n" +
                                "💰 ₱$price | 📦 Qty: $quantity"
                    )
                }

                runOnUiThread {
                    adapter.notifyDataSetChanged()
                }
            }
        })
    }
}