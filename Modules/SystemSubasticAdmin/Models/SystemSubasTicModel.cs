using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Numerics;
using WebApplicationPlanta.Controllers;

namespace WebApplicationPlanta.Models
{


    public class SystemSubasTicModel : SystemSubasTicConnectionController
    {

        public class VQtbSystemSubasTicProduct
        {
            public int Id { get; set; }
            public string ProductName { get; set; }
            public int ProductPrice { get; set; }
            public string ProductDescription { get; set; }
            public string ProductCategory { get; set; }
            public string ProductUuid { get; set; }
            public DateTime TimeStamp { get; set; }

            public int ProductStatus { get; set; }
            public string ProductInventoryPlate { get; set; }
        }

        public class VQtbSystemSubasTicProductImage
        {
            public int Id { get; set; }
            public string ProductImageName { get; set; }
            public string ProductUuid { get; set; }
            public DateTime TimeStamp { get; set; }

        }

        public class VQtbSystemSubasTicProductAuction
        {
            public int Id { get; set; }
            public string ProductUuid { get; set; }
            public string UserName { get; set; }
            public int Amount { get; set; }
            public DateTime TimeStamp { get; set; }

        }
        public class VQtbSystemSubasTicProductFav
        {
            public int Id { get; set; }
            public string ProductUuid { get; set; }
            public string UserName { get; set; }
            public DateTime TimeStamp { get; set; }

        }

        public void VQspSystemSubasTicProductAuctionInsert(VQtbSystemSubasTicProductAuction productAuction)
        {
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProductAuctionInsert", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductUuid", productAuction.ProductUuid);
                cmd.Parameters.AddWithValue("@UserName", productAuction.UserName);
                cmd.Parameters.AddWithValue("@Amount", productAuction.Amount);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public class ProductWithAll
        {
            public VQtbSystemSubasTicProduct Product { get; set; }
            public List<VQtbSystemSubasTicProductImage> Images { get; set; }
            public List<VQtbSystemSubasTicProductAuction> Auction { get; set; }
            public List<VQtbSystemSubasTicProductFav> Fav { get; set; }

        }

        public ProductWithAll GetProductWithAll(string productUuid)
        {
            ProductWithAll ProductWithAll = new ProductWithAll();
            ProductWithAll.Product = GetProductByUuid(productUuid);
            ProductWithAll.Images = GetProductImagesByUuid(productUuid);
            return ProductWithAll;
        }

        private VQtbSystemSubasTicProduct GetProductByUuid(string productUuid)
        {
            VQtbSystemSubasTicProduct product = null;
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProductSelectByUuid", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductUuid", productUuid);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        product = new VQtbSystemSubasTicProduct
                        {
                            //Id = reader.GetFieldValue<Int32>(reader.GetOrdinal("Id")),
                            ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                            ProductPrice = reader.GetInt32(reader.GetOrdinal("ProductPrice")),
                            ProductDescription = reader.GetString(reader.GetOrdinal("ProductDescription")),
                            ProductCategory = reader.GetString(reader.GetOrdinal("ProductCategory")),
                            ProductUuid = reader.GetString(reader.GetOrdinal("ProductUuid")),
                            TimeStamp = reader.GetDateTime(reader.GetOrdinal("TimeStamp")),
                            ProductInventoryPlate = reader.GetString(reader.GetOrdinal("ProductInventoryPlate")),
                        };
                    }
                }
            }
            return product;
        }

        private List<VQtbSystemSubasTicProductImage> GetProductImagesByUuid(string productUuid)
        {
            List<VQtbSystemSubasTicProductImage> images = new List<VQtbSystemSubasTicProductImage>();
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProductImagesSelectByUuid", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductUuid", productUuid);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        VQtbSystemSubasTicProductImage image = new VQtbSystemSubasTicProductImage
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            ProductImageName = reader.GetString(reader.GetOrdinal("ProductImageName")),
                            ProductUuid = reader.GetString(reader.GetOrdinal("ProductUuid")),
                            TimeStamp = reader.GetDateTime(reader.GetOrdinal("TimeStamp"))
                        };
                        images.Add(image);
                    }
                }
            }
            return images;
        }

        public void VQspSystemSubasTicProductInsert(VQtbSystemSubasTicProduct product)
        {
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProductInsert", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@ProductPrice", product.ProductPrice);
                cmd.Parameters.AddWithValue("@ProductDescription", product.ProductDescription);
                cmd.Parameters.AddWithValue("@ProductCategory", product.ProductCategory);
                cmd.Parameters.AddWithValue("@ProductUuid", product.ProductUuid);
                cmd.Parameters.AddWithValue("@ProductInventoryPlate", product.ProductInventoryPlate);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void VQspSystemSubasTicProductImageInsert(VQtbSystemSubasTicProductImage productImage)
        {
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProductImageInsert", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductImageName", productImage.ProductImageName);
                cmd.Parameters.AddWithValue("@ProductUuid", productImage.ProductUuid);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // lista de productos
        private List<ProductWithAll> pi = new List<ProductWithAll>();

        public List<ProductWithAll> VQspSystemSubasTicProducList()
        {
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProducList", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ProductWithAll ProductWithAll = new ProductWithAll();

                        ProductWithAll.Product = new VQtbSystemSubasTicProduct
                        {
                            ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                            ProductPrice = reader.GetInt32(reader.GetOrdinal("ProductPrice")),
                            ProductDescription = reader.GetString(reader.GetOrdinal("ProductDescription")),
                            ProductCategory = reader.GetString(reader.GetOrdinal("ProductCategory")),
                            ProductUuid = reader.GetString(reader.GetOrdinal("ProductUuid")),
                            ProductInventoryPlate = reader.GetString(reader.GetOrdinal("ProductInventoryPlate")),
                            ProductStatus = reader.GetInt32(reader.GetOrdinal("ProductStatus")),
                        };

                        string imagesJson = reader.IsDBNull(reader.GetOrdinal("ProductImages")) ? null : reader.GetString(reader.GetOrdinal("ProductImages"));

                        if (imagesJson != null)
                        {
                            ProductWithAll.Images = System.Text.Json.JsonSerializer.Deserialize<List<VQtbSystemSubasTicProductImage>>(imagesJson);
                        }
                        else
                        {
                            ProductWithAll.Images = new List<VQtbSystemSubasTicProductImage>();
                        }

                        string auctionJson = reader.IsDBNull(reader.GetOrdinal("ProductAuction")) ? null : reader.GetString(reader.GetOrdinal("ProductAuction"));

                        if (auctionJson != null)
                        {
                            ProductWithAll.Auction = System.Text.Json.JsonSerializer.Deserialize<List<VQtbSystemSubasTicProductAuction>>(auctionJson);
                        }
                        else
                        {
                            ProductWithAll.Auction = new List<VQtbSystemSubasTicProductAuction>();
                        }


                        string favJson = reader.IsDBNull(reader.GetOrdinal("ProductFav")) ? null : reader.GetString(reader.GetOrdinal("ProductFav"));

                        if (favJson != null)
                        {
                            ProductWithAll.Fav = System.Text.Json.JsonSerializer.Deserialize<List<VQtbSystemSubasTicProductFav>>(favJson);
                        }
                        else
                        {
                            ProductWithAll.Fav = new List<VQtbSystemSubasTicProductFav>();
                        }



                        pi.Add(ProductWithAll);

                    }
                }
            }
            return pi;
        }

        private ProductWithAll ProductDetail = new ProductWithAll();
        public ProductWithAll VQspSystemSubasTicProductDetail(string Puuid)
        {
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProductDetail", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                cmd.Parameters.AddWithValue("@ProductUuid", Puuid);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ProductWithAll ProductWithAll = new ProductWithAll();
                        ProductWithAll.Images = new List<VQtbSystemSubasTicProductImage>();

                        ProductWithAll.Product = new VQtbSystemSubasTicProduct
                        {
                            ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                            ProductPrice = reader.GetInt32(reader.GetOrdinal("ProductPrice")),
                            ProductDescription = reader.GetString(reader.GetOrdinal("ProductDescription")),
                            ProductCategory = reader.GetString(reader.GetOrdinal("ProductCategory")),
                            ProductUuid = reader.GetString(reader.GetOrdinal("ProductUuid")),
                            ProductInventoryPlate = reader.GetString(reader.GetOrdinal("ProductInventoryPlate")),
                            ProductStatus = reader.GetInt32(reader.GetOrdinal("ProductStatus")),
                        };

                        string imagesJson = reader.IsDBNull(reader.GetOrdinal("ProductImages")) ? null : reader.GetString(reader.GetOrdinal("ProductImages"));
                        
                        if (imagesJson != null)
                        {
                            ProductWithAll.Images = System.Text.Json.JsonSerializer.Deserialize<List<VQtbSystemSubasTicProductImage>>(imagesJson);
                        }

                        string auctionJson = reader.IsDBNull(reader.GetOrdinal("ProductAuction")) ? null : reader.GetString(reader.GetOrdinal("ProductAuction"));

                        if (auctionJson != null)
                        {
                            ProductWithAll.Auction = System.Text.Json.JsonSerializer.Deserialize<List<VQtbSystemSubasTicProductAuction>>(auctionJson);
                        }


                        ProductDetail = ProductWithAll;

                    }
                }
            }
            return ProductDetail;
        }

        public List<ProductWithAll> VQspSystemSubasTicProducListByUserName(string UserName)
        {
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProducListByUserName", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                cmd.Parameters.AddWithValue("@UserName", UserName);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ProductWithAll ProductWithAll = new ProductWithAll();

                        ProductWithAll.Product = new VQtbSystemSubasTicProduct
                        {
                            ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                            ProductPrice = reader.GetInt32(reader.GetOrdinal("ProductPrice")),
                            ProductDescription = reader.GetString(reader.GetOrdinal("ProductDescription")),
                            ProductCategory = reader.GetString(reader.GetOrdinal("ProductCategory")),
                            ProductUuid = reader.GetString(reader.GetOrdinal("ProductUuid")),
                        };

                        string imagesJson = reader.IsDBNull(reader.GetOrdinal("ProductImages")) ? null : reader.GetString(reader.GetOrdinal("ProductImages"));
                        
                        if (imagesJson != null)
                        {
                            ProductWithAll.Images = System.Text.Json.JsonSerializer.Deserialize<List<VQtbSystemSubasTicProductImage>>(imagesJson);
                        }

                        string auctionJson = reader.IsDBNull(reader.GetOrdinal("ProductAuction")) ? null : reader.GetString(reader.GetOrdinal("ProductAuction"));

                        if (auctionJson != null)
                        {
                            ProductWithAll.Auction = System.Text.Json.JsonSerializer.Deserialize<List<VQtbSystemSubasTicProductAuction>>(auctionJson);
                        }


                        pi.Add(ProductWithAll);

                    }
                }
            }
            return pi;
        }

        public List<ProductWithAll> VQspSystemSubasTicProducListLastOferta()
        {
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProducListLastOferta", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ProductWithAll ProductWithAll = new ProductWithAll();

                        ProductWithAll.Product = new VQtbSystemSubasTicProduct
                        {
                            ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                            ProductPrice = reader.GetInt32(reader.GetOrdinal("ProductPrice")),
                            ProductDescription = reader.GetString(reader.GetOrdinal("ProductDescription")),
                            ProductCategory = reader.GetString(reader.GetOrdinal("ProductCategory")),
                            ProductUuid = reader.GetString(reader.GetOrdinal("ProductUuid")),
                        };

                       string imagesJson = reader.IsDBNull(reader.GetOrdinal("ProductImages")) ? null : reader.GetString(reader.GetOrdinal("ProductImages"));
                        
                        if (imagesJson != null)
                        {
                            ProductWithAll.Images = System.Text.Json.JsonSerializer.Deserialize<List<VQtbSystemSubasTicProductImage>>(imagesJson);
                        }

                        string auctionJson = reader.IsDBNull(reader.GetOrdinal("ProductAuction")) ? null : reader.GetString(reader.GetOrdinal("ProductAuction"));

                        if (auctionJson != null)
                        {
                            ProductWithAll.Auction = System.Text.Json.JsonSerializer.Deserialize<List<VQtbSystemSubasTicProductAuction>>(auctionJson);
                        }


                        pi.Add(ProductWithAll);

                    }
                }
            }
            return pi;
        }

        public void VQspSystemSubasTicProductFavInsert(VQtbSystemSubasTicProductAuction productAuction)
        {
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProductFavInsert", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductUuid", productAuction.ProductUuid);
                cmd.Parameters.AddWithValue("@UserName", productAuction.UserName);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public class VQtbSystemSubasTicProductCategory
        {
            public int Id { get; set; }
            public string CategoryName { get; set; }
        }

        public List<VQtbSystemSubasTicProductCategory> GetProductCategories()
        {
            return new List<VQtbSystemSubasTicProductCategory>
            {
                new VQtbSystemSubasTicProductCategory { Id = 1, CategoryName = "Monitor" },
                new VQtbSystemSubasTicProductCategory { Id = 2, CategoryName = "Computador" },
                new VQtbSystemSubasTicProductCategory { Id = 3, CategoryName = "Otro" }
            };
        }

        public class VQtbSystemSubasTicProductStatus
        {
            public int Id { get; set; }
            public string StatusName { get; set; }
        }

        public List<VQtbSystemSubasTicProductStatus> GetProductStatus()
        {
            return new List<VQtbSystemSubasTicProductStatus>
            {
                new VQtbSystemSubasTicProductStatus { Id = 0, StatusName = "Desactivado" },
                new VQtbSystemSubasTicProductStatus { Id = 1, StatusName = "Activado" },
                new VQtbSystemSubasTicProductStatus { Id = 2, StatusName = "Subastado" }
            };
        }

        public void VQspSystemSubasTicProductUpdate(VQtbSystemSubasTicProduct product)
        {
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProductUpdate", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@ProductPrice", product.ProductPrice);
                cmd.Parameters.AddWithValue("@ProductDescription", product.ProductDescription);
                cmd.Parameters.AddWithValue("@ProductCategory", product.ProductCategory);
                cmd.Parameters.AddWithValue("@ProductUuid", product.ProductUuid);
                cmd.Parameters.AddWithValue("@ProductInventoryPlate", product.ProductInventoryPlate);
                cmd.Parameters.AddWithValue("@ProductStatus", product.ProductStatus);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void VQspSystemSubasTicProductImageDelete(string ProductUuid, int ImagenId)
        {
            using (SqlConnection conn = new SqlConnection(cnnstr))
            {
                SqlCommand cmd = new SqlCommand("VQspSystemSubasTicProductImageDelete", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductUuid", ProductUuid);
                cmd.Parameters.AddWithValue("@ProductImageId", ImagenId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }



    }
}
